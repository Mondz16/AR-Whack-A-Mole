using System;
using UnityEngine;
using Valari.WhackAMole.Manager;
using Valari.WhackAMole.SO;

namespace Valari.WhackAMole.Systems
{
    public class LifelineSystem : MonoBehaviour
    {
        public static LifelineSystem Instance => _instance;
        private static LifelineSystem _instance;

        [SerializeField] private GameSetting gameSettings;
        
        public event Action<float> OnLifelineChanged;
        public event Action OnLifelineDepleted;
        
        public float CurrentLifeline { get; private set; }
        public float LifelinePercentage => gameSettings != null ? CurrentLifeline / gameSettings.maxLifeline : 0f;
        
        private bool isGameActive;
        private float _drainAccumulator;
        private const float DrainUpdateInterval = 0.1f;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void OnEnable()
        {
            GameManager.OnGameStart += OnGameStart;
            GameManager.OnGameEnd += OnGameEnd;
        }

        private void OnDisable()
        {
            GameManager.OnGameStart -= OnGameStart;
            GameManager.OnGameEnd -= OnGameEnd;
        }

        private void Start()
        {
            if (gameSettings == null)
            {
                Debug.LogError("LifelineSystem: GameSettings not assigned!");
                return;
            }
            
            ResetLifeline();
            
            // Subscribe to game events
        }

        private void Update()
        {
            if (!isGameActive || gameSettings == null || CurrentLifeline <= gameSettings.minLifeline)
                return;

            _drainAccumulator += Time.deltaTime;
            if (_drainAccumulator < DrainUpdateInterval)
                return;
            float dt = _drainAccumulator;
            _drainAccumulator = 0f;

            float drainRate = DifficultyManager.Instance != null
                ? DifficultyManager.Instance.CurrentDifficulty.lifelineDrainRate
                : gameSettings.lifelineDrainRate;
            CurrentLifeline -= drainRate * dt;
            CurrentLifeline = Mathf.Max(CurrentLifeline, gameSettings.minLifeline);
            OnLifelineChanged?.Invoke(CurrentLifeline);

            if (CurrentLifeline <= gameSettings.minLifeline)
            {
                OnLifelineDepleted?.Invoke();
                GameManager.Instance.OnTriggerGameEndedEvent();
            }
        }

        public void OnMoleHit()
        {
            if (gameSettings == null || !isGameActive) return;
            
            // Get difficulty-based lifeline gain
            float lifelineGain = gameSettings.lifelineGainPerMole;
            if (DifficultyManager.Instance != null)
            {
                lifelineGain = DifficultyManager.Instance.CurrentDifficulty.lifelineGainPerMole;
            }
            
            // Gain lifeline from hitting a mole
            CurrentLifeline += lifelineGain;
            CurrentLifeline = Mathf.Min(CurrentLifeline, gameSettings.maxLifeline);
            
            OnLifelineChanged?.Invoke(CurrentLifeline);
        }

        public void OnBombHit()
        {
            if (gameSettings == null || !isGameActive) return;
            
            // Lose lifeline from hitting a bomb
            CurrentLifeline += gameSettings.bombLifelinePenalty;
            CurrentLifeline = Mathf.Max(CurrentLifeline, gameSettings.minLifeline);
            
            OnLifelineChanged?.Invoke(CurrentLifeline);
        }

        private void OnGameStart()
        {
            isGameActive = true;
        }

        private void OnGameEnd()
        {
            isGameActive = false;
        }

        public void ResetLifeline()
        {
            CurrentLifeline = gameSettings.maxLifeline;
            isGameActive = false;
            OnLifelineChanged?.Invoke(CurrentLifeline);
        }
    }
}
