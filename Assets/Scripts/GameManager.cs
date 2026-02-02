using System;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using Valari.WhackAMole.Controller;
using Valari.WhackAMole.Enum;
using Valari.WhackAMole.Systems;

namespace Valari.WhackAMole.Manager
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;

        public static GameManager Instance => _instance;
        [SerializeField] private bool logTransitions = false;
        
        public static event Action OnPreGame;
        public static event Action OnGameStart;
        public static event Action OnGameEnd;
        public static event Action<bool> OnGamePause;

        public GameState State { get; private set; }

        private void Awake()
        {
            if (_instance != null && _instance != this){
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void SetState(GameState next){
            if (logTransitions) Debug.Log($"#{GetType().Name}# SetState -> {next}");
            State = next;
            switch(next){
                case GameState.PreGame:
                    OnPreGame?.Invoke();
                    break;
                case GameState.Playing:
                    OnGameStart?.Invoke();
                    break;
                case GameState.Ended:
                    OnGameEnd?.Invoke();
                    break;
            }
        }

        private void Start()
        {
            SetState(GameState.PreGame);
        }

        [Button()]
        public void OnTriggerGameStartEvent()
        {
            SetState(GameState.Playing);
        }

        [Button()]
        public void OnTriggerGameEndedEvent()
        {
            SetState(GameState.Ended);
        }

        public void StartGame()
        {
            SetState(GameState.Playing);
        }

        public void EndGame()
        {
            SetState(GameState.Ended);
        }

        public void ResetGame()
        {
            ScoreSystem.Instance.ResetScore();
            LifelineSystem.Instance.ResetLifeline();
            
            // Reset difficulty when starting a new game
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.ResetDifficulty();
            }
            
            SetState(GameState.Playing);
        }

        public void OnTriggerGamePauseEvent(bool pause)
        {
            SetState(pause ? GameState.Paused : GameState.Playing);
        }
    }
}