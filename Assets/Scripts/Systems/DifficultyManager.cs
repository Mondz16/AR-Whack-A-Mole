using System;
using UnityEngine;
using Valari.WhackAMole.Manager;
using Valari.WhackAMole.SO;

namespace Valari.WhackAMole.Systems
{
    public class DifficultyManager : MonoBehaviour
    {
        public static DifficultyManager Instance => _instance;
        private static DifficultyManager _instance;

        [SerializeField] private GameSetting gameSettings;
        
        public event Action<int> OnDifficultyLevelChanged;
        public event Action<DifficultyParameters> OnDifficultyParametersChanged;
        
        public int CurrentDifficultyLevel { get; private set; } = 1;
        public DifficultyParameters CurrentDifficulty { get; private set; }
        
        private float gameStartTime;
        private int totalMolesHit;
        private int totalBombsHit;
        private float _nextDifficultyCheckTime;
        private const float DifficultyCheckInterval = 0.5f;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void Start()
        {
            if (gameSettings == null)
            {
                Debug.LogError("DifficultyManager: GameSettings not assigned!");
                return;
            }

            GameManager.OnGameStart += ResetDifficulty;
        }

        private void OnDestroy()
        {
            GameManager.OnGameStart -= ResetDifficulty;
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != Valari.WhackAMole.Enum.GameState.Playing)
                return;
            if (Time.unscaledTime < _nextDifficultyCheckTime)
                return;
            _nextDifficultyCheckTime = Time.unscaledTime + DifficultyCheckInterval;
            CheckForDifficultyIncrease();
        }

        public void OnMoleHit()
        {
            totalMolesHit++;
            CheckForDifficultyIncrease();
        }

        public void OnBombHit()
        {
            totalBombsHit++;
            // Bombs might decrease difficulty slightly
            CheckForDifficultyDecrease();
        }

        private void CheckForDifficultyIncrease()
        {
            if (gameSettings == null) return;

            float timeSinceStart = Time.time - gameStartTime;
            int newLevel = CalculateDifficultyLevel(timeSinceStart, totalMolesHit);
            
            if (newLevel > CurrentDifficultyLevel)
            {
                CurrentDifficultyLevel = newLevel;
                UpdateDifficultyParameters();
                OnDifficultyLevelChanged?.Invoke(CurrentDifficultyLevel);
                OnDifficultyParametersChanged?.Invoke(CurrentDifficulty);
                
                Debug.Log($"Difficulty increased to level {CurrentDifficultyLevel}");
            }
        }

        private void CheckForDifficultyDecrease()
        {
            if (gameSettings == null) return;

            // Only decrease difficulty if player is struggling (too many bombs hit)
            float bombHitRatio = (float)totalBombsHit / Mathf.Max(1, totalMolesHit + totalBombsHit);
            if (bombHitRatio > gameSettings.difficultyDecreaseThreshold && CurrentDifficultyLevel > 1)
            {
                CurrentDifficultyLevel = Mathf.Max(1, CurrentDifficultyLevel - 1);
                UpdateDifficultyParameters();
                OnDifficultyLevelChanged?.Invoke(CurrentDifficultyLevel);
                OnDifficultyParametersChanged?.Invoke(CurrentDifficulty);
                
                Debug.Log($"Difficulty decreased to level {CurrentDifficultyLevel} due to struggling");
            }
        }

        private int CalculateDifficultyLevel(float timeSinceStart, int molesHit)
        {
            if (gameSettings == null) return 1;

            // Base level on time progression
            int timeBasedLevel = Mathf.FloorToInt(timeSinceStart / gameSettings.difficultyTimeInterval) + 1;
            
            // Cap at maximum difficulty level
            return Mathf.Min(timeBasedLevel, gameSettings.maxDifficultyLevel);
        }

        private void UpdateDifficultyParameters()
        {
            if (gameSettings == null) return;

            CurrentDifficulty = new DifficultyParameters
            {
                moleCount = CalculateMoleCount(),
                minSpawnInterval = CalculateMinSpawnInterval(),
                maxSpawnInterval = CalculateMaxSpawnInterval(),
                moleVisibleDuration = CalculateMoleVisibleDuration(),
                moleRiseSpeed = CalculateMoleRiseSpeed(),
                moleFallSpeed = CalculateMoleFallSpeed(),
                bombSpawnChance = CalculateBombSpawnChance(),
                baseScorePerMole = CalculateBaseScorePerMole(),
                lifelineDrainRate = CalculateLifelineDrainRate(),
                lifelineGainPerMole = CalculateLifelineGainPerMole()
            };
        }

        private int CalculateMoleCount()
        {
            return Mathf.Min(
                gameSettings.moleCount + (CurrentDifficultyLevel - 1) * gameSettings.moleCountIncreasePerLevel,
                gameSettings.maxMoleCount
            );
        }

        private float CalculateMinSpawnInterval()
        {
            return Mathf.Max(
                gameSettings.minSpawnInterval - (CurrentDifficultyLevel - 1) * gameSettings.spawnIntervalDecreasePerLevel,
                gameSettings.minSpawnIntervalLimit
            );
        }

        private float CalculateMaxSpawnInterval()
        {
            return Mathf.Max(
                gameSettings.maxSpawnInterval - (CurrentDifficultyLevel - 1) * gameSettings.spawnIntervalDecreasePerLevel,
                gameSettings.minSpawnIntervalLimit
            );
        }

        private float CalculateMoleVisibleDuration()
        {
            return Mathf.Max(
                gameSettings.moleVisibleDuration - (CurrentDifficultyLevel - 1) * gameSettings.moleVisibleDurationDecreasePerLevel,
                gameSettings.minMoleVisibleDuration
            );
        }

        private float CalculateMoleRiseSpeed()
        {
            return gameSettings.moleRiseSpeed + (CurrentDifficultyLevel - 1) * gameSettings.moleSpeedIncreasePerLevel;
        }

        private float CalculateMoleFallSpeed()
        {
            return gameSettings.moleFallSpeed + (CurrentDifficultyLevel - 1) * gameSettings.moleSpeedIncreasePerLevel;
        }

        private float CalculateBombSpawnChance()
        {
            return Mathf.Min(
                gameSettings.bombSpawnChance + (CurrentDifficultyLevel - 1) * gameSettings.bombSpawnChanceIncreasePerLevel,
                gameSettings.maxBombSpawnChance
            );
        }

        private int CalculateBaseScorePerMole()
        {
            return Mathf.RoundToInt(
                gameSettings.baseScorePerMole * (1f + (CurrentDifficultyLevel - 1) * gameSettings.scoreMultiplierPerLevel)
            );
        }

        private float CalculateLifelineDrainRate()
        {
            return gameSettings.lifelineDrainRate + (CurrentDifficultyLevel - 1) * gameSettings.lifelineDrainIncreasePerLevel;
        }

        private float CalculateLifelineGainPerMole()
        {
            return gameSettings.lifelineGainPerMole + (CurrentDifficultyLevel - 1) * gameSettings.lifelineGainIncreasePerLevel;
        }

        public void ResetDifficulty()
        {
            CurrentDifficultyLevel = 1;
            gameStartTime = Time.time;
            totalMolesHit = 0;
            totalBombsHit = 0;
            UpdateDifficultyParameters();
            OnDifficultyLevelChanged?.Invoke(CurrentDifficultyLevel);
            OnDifficultyParametersChanged?.Invoke(CurrentDifficulty);
        }

        public void StartGame()
        {
            gameStartTime = Time.time;
        }
    }

    [System.Serializable]
    public struct DifficultyParameters
    {
        public int moleCount;
        public float minSpawnInterval;
        public float maxSpawnInterval;
        public float moleVisibleDuration;
        public float moleRiseSpeed;
        public float moleFallSpeed;
        public float bombSpawnChance;
        public int baseScorePerMole;
        public float lifelineDrainRate;
        public float lifelineGainPerMole;
    }
}
