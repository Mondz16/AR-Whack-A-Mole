using System;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using Valari.WhackAMole.Data;
using Valari.WhackAMole.Manager;
using Valari.WhackAMole.SO;

namespace Valari.WhackAMole.Systems
{
    public class ScoreSystem : MonoBehaviour
    {
        public static ScoreSystem Instance => _instance;
        private static ScoreSystem _instance;

        [SerializeField] private GameSetting gameSettings;
        
        public event Action<int> OnScoreChanged;
        public event Action<float> OnMultiplierChanged;
        
        public int CurrentScore { get; private set; }
        public float CurrentMultiplier { get; private set; } = 1f;
        
        private float multiplierTimer;
        private bool isMultiplierActive;
        private Coroutine _multiplierRoutine;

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
                Debug.LogError("ScoreSystem: GameSettings not assigned!");
                return;
            }
            
            ResetScore();
        }

        private void OnDisable()
        {
            if (_multiplierRoutine != null)
            {
                StopCoroutine(_multiplierRoutine);
                _multiplierRoutine = null;
            }
        }

        private void StartMultiplierCountdown(float duration)
        {
            if (_multiplierRoutine != null)
                StopCoroutine(_multiplierRoutine);
            _multiplierRoutine = StartCoroutine(MultiplierCountdownRoutine(duration));
        }

        private System.Collections.IEnumerator MultiplierCountdownRoutine(float duration)
        {
            yield return new WaitForSeconds(duration);
            _multiplierRoutine = null;
            ResetMultiplier();
        }

        public void OnMoleHit()
        {
            if (gameSettings == null) return;
            
            // Get difficulty-based score value
            int baseScore = gameSettings.baseScorePerMole;
            if (DifficultyManager.Instance != null)
            {
                baseScore = DifficultyManager.Instance.CurrentDifficulty.baseScorePerMole;
            }
            
            // Add to multiplier
            if (isMultiplierActive)
            {
                // Extend timer and increase multiplier
                multiplierTimer = gameSettings.multiplierDuration;
                CurrentMultiplier = Mathf.Min(CurrentMultiplier + gameSettings.multiplierIncrease, gameSettings.maxMultiplier);
                StartMultiplierCountdown(multiplierTimer);
            }
            else
            {
                // Start new multiplier
                isMultiplierActive = true;
                multiplierTimer = gameSettings.multiplierDuration;
                CurrentMultiplier = 1f + gameSettings.multiplierIncrease;
                StartMultiplierCountdown(multiplierTimer);
            }
            
            // Calculate and add score
            int scoreToAdd = Mathf.RoundToInt(baseScore * CurrentMultiplier);
            CurrentScore += scoreToAdd;
            
            // Notify listeners
            OnScoreChanged?.Invoke(CurrentScore);
            OnMultiplierChanged?.Invoke(CurrentMultiplier);
        }

        public void OnBombHit()
        {
            if (gameSettings == null) return;
            
            // Reset multiplier when hitting a bomb
            ResetMultiplier();
            
            // Apply score penalty
            CurrentScore += gameSettings.bombScorePenalty;
            CurrentScore = Mathf.Max(CurrentScore, 0); // Don't go below 0
            
            // Notify listeners
            OnScoreChanged?.Invoke(CurrentScore);
        }

        private void ResetMultiplier()
        {
            isMultiplierActive = false;
            CurrentMultiplier = 1f;
            OnMultiplierChanged?.Invoke(CurrentMultiplier);
        }

        public void ResetScore()
        {
            CurrentScore = 0;
            ResetMultiplier();
            OnScoreChanged?.Invoke(CurrentScore);
        }
    }
}
