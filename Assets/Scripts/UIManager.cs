using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Valari.WhackAMole.Systems;

namespace Valari.WhackAMole.Manager
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject _mainPanel, _inGamePanel, _postGamePanel, _pauseGamePanel;
        
        [Header("In-Game UI")]
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _multiplierText;
        [SerializeField] private Slider _lifelineSlider;
        [SerializeField] private TMP_Text _lifelineText;

        [SerializeField] private DOTweenAnimation _multiplierAnim;
        
        [Header("Post-Game UI")]
        [SerializeField] private TMP_Text _finalScoreText;
        [SerializeField] private float _scoreCountDuration = 2f;
        [SerializeField] private Ease _scoreCountEase = Ease.OutCubic;

        private int _prevMultiplier = 0;
        private int _finalScore = 0;
        
        private ScoreSystem _scoreSystem;
        private LifelineSystem _lifelineSystem;

        private void OnEnable()
        {
            GameManager.OnPreGame += ShowMain;
            GameManager.OnGameStart += ShowInGame;
            GameManager.OnGameEnd += ShowPost;
            GameManager.OnGamePause += ShowPause;
        }

        private void OnDisable()
        {
            GameManager.OnPreGame -= ShowMain;
            GameManager.OnGameStart -= ShowInGame;
            GameManager.OnGameEnd -= ShowPost;
            GameManager.OnGamePause -= ShowPause;
        }

        private void Start()
        {
            _scoreSystem = ScoreSystem.Instance;
            _lifelineSystem = LifelineSystem.Instance;
            
            if (_scoreSystem != null)
            {
                _scoreSystem.OnScoreChanged += UpdateScoreDisplay;
                _scoreSystem.OnMultiplierChanged += UpdateMultiplierDisplay;
            }
            
            if (_lifelineSystem != null)
            {
                _lifelineSystem.OnLifelineChanged += UpdateLifelineDisplay;
            }
        }
        
        private void OnDestroy()
        {
            if (_scoreSystem != null)
            {
                _scoreSystem.OnScoreChanged -= UpdateScoreDisplay;
                _scoreSystem.OnMultiplierChanged -= UpdateMultiplierDisplay;
            }
            
            if (_lifelineSystem != null)
            {
                _lifelineSystem.OnLifelineChanged -= UpdateLifelineDisplay;
            }
        }

        private void ShowMain()  => Set(_mainPanel);
        private void ShowInGame()=> Set(_inGamePanel);
        private void ShowPost()  
        {
            Set(_postGamePanel);
            AnimateFinalScore();
        }
        private void ShowPause(bool p) { _pauseGamePanel.SetActive(p); }
        
        private void Set(GameObject active)
        {
            _mainPanel.SetActive(active == _mainPanel);
            _inGamePanel.SetActive(active == _inGamePanel);
            _postGamePanel.SetActive(active == _postGamePanel);
        }

        private void UpdateScoreDisplay(int score)
        {
            if (_scoreText != null)
                _scoreText.text = $"{score}";

            // Store the final score for animation
            _finalScore = score;
        }

        private void UpdateMultiplierDisplay(float multiplier)
        {
            int x = Mathf.FloorToInt(multiplier);
            if (_multiplierText != null && _prevMultiplier != x)
            {
                _multiplierAnim.DORestart();
                _multiplierText.text = $"x{x:F1}";
                _prevMultiplier = x;
                // Play multiplier increase SFX
                if (Valari.WhackAMole.Audio.AudioManager.Instance != null)
                {
                    Valari.WhackAMole.Audio.AudioManager.Instance.PlayMultiplierIncreaseSFX();
                }
            }
        }

        private void UpdateLifelineDisplay(float lifeline)
        {
            if (_lifelineSystem != null)
            {
                float percentage = _lifelineSystem.LifelinePercentage;
                
                if (_lifelineSlider != null)
                    _lifelineSlider.value = percentage;
                    
                if (_lifelineText != null)
                    _lifelineText.text = $"{lifeline:F0}%";
            }
        }

        private void AnimateFinalScore()
        {
            if (_finalScoreText == null) return;

            // Start the counter from 0
            _finalScoreText.text = "0";
            
            // Animate the counter to the final score
            DOTween.To(() => 0, x => _finalScoreText.text = $"{x:N0}", _finalScore, _scoreCountDuration)
                .SetEase(_scoreCountEase)
                .OnComplete(() => {
                    // Ensure we end with the exact final score
                    _finalScoreText.text = $"{_finalScore}";
                });
        }
    }
}