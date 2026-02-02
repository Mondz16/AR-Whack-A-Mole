using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valari.WhackAMole.SO;
using Valari.WhackAMole.Systems;
using Valari.WhackAMole.Controller;
using Random = UnityEngine.Random;

namespace Valari.WhackAMole.Manager
{
    public class MoleManager : MonoBehaviour
    {
        [Header("Hex Grid Settings")]
        public MoleSpawner spawnerPrefab;
        [SerializeField] private GameSetting _gameSetting;

        public Vector3 origin = Vector3.zero;
        public Transform parentForSpawners;
        private List<MoleSpawner> _moleSpawnerList = new List<MoleSpawner>();
        private int _lastScore;
        // Reusable buffers to avoid per-loop allocations
        private readonly List<MoleSpawner> _availableSpawnersBuffer = new List<MoleSpawner>(32);
        private readonly List<MoleSpawner> _spawnedBuffer = new List<MoleSpawner>(16);

        private void OnEnable()
        {
            GameManager.OnPreGame += SpawnHexGrid;
            GameManager.OnGameStart += StartSpawningMole;
            GameManager.OnGameEnd += StopSpawningMole;
            
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnDifficultyParametersChanged += OnDifficultyChanged;
            }
        }

        private void OnDisable()
        {
            GameManager.OnPreGame -= SpawnHexGrid;
            GameManager.OnGameStart -= StartSpawningMole;
            GameManager.OnGameEnd -= StopSpawningMole;
            
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnDifficultyParametersChanged -= OnDifficultyChanged;
            }
        }

        private void Start()
        {
            if (ScoreSystem.Instance != null)
            {
                _lastScore = ScoreSystem.Instance.CurrentScore;
                ScoreSystem.Instance.OnScoreChanged += OnScoreChanged;
            }
        }

        private void OnDestroy()
        {
            if (ScoreSystem.Instance != null)
            {
                ScoreSystem.Instance.OnScoreChanged -= OnScoreChanged;
            }
        }

        private void OnScoreChanged(int newScore)
        {
            // Heuristic: a bomb hit applies a negative score change; detect drop
            if (newScore < _lastScore)
            {
                ForceHideActiveMoles();
            }
            _lastScore = newScore;
        }

        private void ForceHideActiveMoles()
        {
            for (int i = 0; i < _moleSpawnerList.Count; i++)
            {
                var spawner = _moleSpawnerList[i];
                if (spawner != null)
                    spawner.ForceHideIfActive();
            }
        }

        private void StartSpawningMole()
        {
            StartCoroutine(StartSpawningMoleRoutine());
        }

        private void StopSpawningMole()
        {
            StopAllCoroutines();
        }

        private IEnumerator StartSpawningMoleRoutine()
        {
            var rng = new System.Random();
            while (true)
            {
                // Build available list without allocations
                _availableSpawnersBuffer.Clear();
                for (int i = 0; i < _moleSpawnerList.Count; i++)
                {
                    var sp = _moleSpawnerList[i];
                    if (sp != null && !sp.IsBusy)
                    {
                        _availableSpawnersBuffer.Add(sp);
                    }
                }

                if (_availableSpawnersBuffer.Count > 0)
                {
                    // Get current difficulty parameters
                    var difficulty = DifficultyManager.Instance?.CurrentDifficulty ?? GetDefaultDifficulty();
                    
                    // Shuffle and take up to moleCount
                    for (int i = 0; i < _availableSpawnersBuffer.Count; i++)
                    {
                        int j = rng.Next(i, _availableSpawnersBuffer.Count);
                        (_availableSpawnersBuffer[i], _availableSpawnersBuffer[j]) = (_availableSpawnersBuffer[j], _availableSpawnersBuffer[i]);
                    }
                    int toSpawn = Mathf.Min(difficulty.moleCount, _availableSpawnersBuffer.Count);
                    _spawnedBuffer.Clear();
                    
                    // Spawn moles
                    for (int i = 0; i < toSpawn; i++)
                    {
                        _availableSpawnersBuffer[i].SpawnMole();
                        _spawnedBuffer.Add(_availableSpawnersBuffer[i]);
                    }
                    
                    // Randomly decide whether to spawn a bomb at a different location
                    if (Random.value < difficulty.bombSpawnChance && _availableSpawnersBuffer.Count > toSpawn)
                    {
                        // Find available spawners that weren't used for moles
                        int remainingCount = _availableSpawnersBuffer.Count - toSpawn;
                        if (remainingCount > 0)
                        {
                            // Pick a random remaining spawner for the bomb
                            int bombIndex = rng.Next(0, remainingCount);
                            var bombSpawner = _availableSpawnersBuffer[toSpawn + bombIndex];
                            bombSpawner.SpawnBomb();
                            _spawnedBuffer.Add(bombSpawner);
                        }
                    }

                    // Wait for all spawned to complete without allocating predicates
                    bool anyBusy;
                    do
                    {
                        anyBusy = false;
                        for (int i = 0; i < _spawnedBuffer.Count; i++)
                        {
                            var s = _spawnedBuffer[i];
                            if (s != null && s.IsBusy)
                            {
                                anyBusy = true;
                                break;
                            }
                        }
                        if (anyBusy)
                            yield return null;
                    } while (anyBusy);
                }

                // Use difficulty-based spawn interval
                var currentDifficulty = DifficultyManager.Instance?.CurrentDifficulty ?? GetDefaultDifficulty();
                yield return new WaitForSeconds(Random.Range(currentDifficulty.minSpawnInterval, currentDifficulty.maxSpawnInterval));
            }
        }

        private void SpawnHexGrid()
        {
            if (spawnerPrefab == null)
            {
                Debug.LogWarning("MoleManager: spawnerPrefab is not assigned.");
                return;
            }

            if (_gameSetting.rows <= 0 || _gameSetting.columns <= 0)
            {
                Debug.LogWarning("MoleManager: rows and columns must be > 0.");
                return;
            }

            // Hex metrics for pointy-topped hexes
            float hexWidth = Mathf.Sqrt(3f) * _gameSetting.cellRadius;       // distance center-to-center horizontally without gap
            float hexVerticalStep = 1.5f * _gameSetting.cellRadius;           // vertical step between rows without gap

            float stepX = hexWidth + _gameSetting.gap;
            float stepZ = hexVerticalStep + _gameSetting.gap;

            _moleSpawnerList = new List<MoleSpawner>();
            for (int r = 0; r < _gameSetting.rows; r++)
            {
                float rowOffsetX = (r % 2 == 0) ? 0f : stepX * 0.5f;
                for (int c = 0; c < _gameSetting.columns; c++)
                {
                    float x = origin.x + rowOffsetX + c * stepX;
                    float z = origin.z + r * stepZ;
                    Vector3 position = new Vector3(x, 0, z);
                    var spawner = Instantiate(spawnerPrefab, parentForSpawners);
                    spawner.transform.localPosition = position;
                    spawner.transform.rotation = Quaternion.identity;
                    spawner.Initialize();
                    
                    // Initialize with default difficulty
                    var defaultDifficulty = GetDefaultDifficulty();
                    spawner.UpdateDifficultyParameters(defaultDifficulty);
                    
                    _moleSpawnerList.Add(spawner);
                }
            }
        }

        private void OnDifficultyChanged(DifficultyParameters newDifficulty)
        {
            // Update all existing spawners with new difficulty parameters
            foreach (var spawner in _moleSpawnerList)
            {
                if (spawner != null)
                {
                    spawner.UpdateDifficultyParameters(newDifficulty);
                }
            }
        }

        private DifficultyParameters GetDefaultDifficulty()
        {
            return new DifficultyParameters
            {
                moleCount = _gameSetting.moleCount,
                minSpawnInterval = _gameSetting.minSpawnInterval,
                maxSpawnInterval = _gameSetting.maxSpawnInterval,
                moleVisibleDuration = _gameSetting.moleVisibleDuration,
                moleRiseSpeed = _gameSetting.moleRiseSpeed,
                moleFallSpeed = _gameSetting.moleFallSpeed,
                bombSpawnChance = _gameSetting.bombSpawnChance,
                baseScorePerMole = _gameSetting.baseScorePerMole,
                lifelineDrainRate = _gameSetting.lifelineDrainRate,
                lifelineGainPerMole = _gameSetting.lifelineGainPerMole
            };
        }
    }
}