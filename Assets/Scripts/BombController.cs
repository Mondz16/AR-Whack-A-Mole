using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Serialization;
using Valari.WhackAMole.Interface;
using Valari.WhackAMole.Manager;
using Valari.WhackAMole.SO;
using Valari.WhackAMole.Systems;
using DG.Tweening;

namespace Valari.WhackAMole.Controller
{
    public class BombController : MonoBehaviour, IHittable
    {
        [Header("Pop Settings")] [SerializeField]
        private GameSetting _gameSettingSO;

        [Header("Masking Settings")] [SerializeField]
        private ParticleSystem _sparkFX;
        [SerializeField] private Renderer bombRenderer;
        [SerializeField] private string maskHeightProperty = "_MaskHeight";
        [SerializeField] private float maskHeightUp = 1f;
        [SerializeField] private float maskHeightDown = -1f;

        private static readonly int MaskHeightId = Shader.PropertyToID("_MaskHeight");

        private Vector3 baseLocalPosition;
        private Vector3 initialBaseLocalPosition;
        private MaterialPropertyBlock _maskBlock;
        private float _cachedMaskHeight;
        public bool IsRunning;

        void Awake()
        {
            initialBaseLocalPosition = transform.localPosition;
            baseLocalPosition = initialBaseLocalPosition;
            transform.localPosition = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);

            if (bombRenderer != null)
            {
                _maskBlock = new MaterialPropertyBlock();
                _cachedMaskHeight = maskHeightDown;
                SetMaskHeight(maskHeightDown);
            }
        }

        public void ShowBomb(DifficultyParameters difficulty)
        {
            if (!IsRunning)
            {
                StartCoroutine(PopRoutine(difficulty));
            }
        }

        public void ShowBomb()
        {
            // Fallback to default difficulty if none provided
            var defaultDifficulty = new DifficultyParameters
            {
                moleVisibleDuration = _gameSettingSO.moleVisibleDuration,
                moleRiseSpeed = _gameSettingSO.moleRiseSpeed,
                moleFallSpeed = _gameSettingSO.moleFallSpeed
            };
            ShowBomb(defaultDifficulty);
        }

        private IEnumerator PopRoutine(DifficultyParameters difficulty)
        {
            IsRunning = true;

            Vector3 upPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleUpOffsetY, 0f);
            Vector3 downPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);

            // Rise with InElastic easing - animate both position and mask
            Tween riseTween = transform.DOLocalMove(upPos, difficulty.moleRiseSpeed)
                .SetEase(Ease.InElastic);
            Tween maskRiseTween = DOTween.To(() => GetMaskHeight(), x => SetMaskHeight(x), maskHeightUp, difficulty.moleRiseSpeed)
                .SetEase(Ease.InElastic);
            
            yield return riseTween.WaitForCompletion();
            yield return maskRiseTween.WaitForCompletion();
            
            _sparkFX.gameObject.SetActive(true);
            _sparkFX.Play();
            
            // Stay visible
            yield return new WaitForSeconds(Mathf.Max(0f, difficulty.moleVisibleDuration));

            // Fall with OutElastic easing - animate both position and mask
            Tween fallTween = transform.DOLocalMove(downPos, difficulty.moleFallSpeed)
                .SetEase(Ease.OutElastic);
            Tween maskFallTween = DOTween.To(() => GetMaskHeight(), x => SetMaskHeight(x), maskHeightDown, difficulty.moleFallSpeed)
                .SetEase(Ease.OutElastic);
            
            yield return fallTween.WaitForCompletion();
            
            _sparkFX.Stop();
            _sparkFX.gameObject.SetActive(false);
            
            yield return maskFallTween.WaitForCompletion();
            
            IsRunning = false;
            gameObject.SetActive(false);
        }

        private IEnumerator PopRoutine()
        {
            // Fallback to default difficulty
            var defaultDifficulty = new DifficultyParameters
            {
                moleVisibleDuration = _gameSettingSO.moleVisibleDuration,
                moleRiseSpeed = _gameSettingSO.moleRiseSpeed,
                moleFallSpeed = _gameSettingSO.moleFallSpeed
            };
            yield return StartCoroutine(PopRoutine(defaultDifficulty));
        }

        public void ForceHide()
        {
            FXPool.Instance.GetBombFX(transform.position, transform.rotation);
            StopAllCoroutines();
            
            // Kill any existing DoTween animations on this transform
            transform.DOKill();
            
            // Immediately move to down position and reset mask
            Vector3 downPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);
            transform.localPosition = downPos;
            SetMaskHeight(maskHeightDown);
            IsRunning = false;
            gameObject.SetActive(false);
        }

        [ContextMenu("Bomb/Force Hide Now")]
        private void CM_ForceHide()
        {
            ForceHide();
        }

        private void SetMaskHeight(float height)
        {
            if (bombRenderer == null || _maskBlock == null) return;
            _cachedMaskHeight = height;
            _maskBlock.SetFloat(MaskHeightId, height);
            bombRenderer.SetPropertyBlock(_maskBlock);
        }

        private float GetMaskHeight()
        {
            return _cachedMaskHeight;
        }

        public void OnHit(Vector3 hitPoint)
        {
            // Bomb hit - this should probably reduce score or lifeline instead of increasing it
            ScoreSystem.Instance.OnBombHit();
            LifelineSystem.Instance.OnBombHit();
            
            // Play bomb SFX
            if (Valari.WhackAMole.Audio.AudioManager.Instance != null)
            {
                Valari.WhackAMole.Audio.AudioManager.Instance.PlayBombSFX();
            }
            
            // Notify difficulty manager
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnBombHit();
            }
            
            ForceHide();
        }

        private void OnDisable()
        {
            // Ensure tweens are killed when disabled to avoid orphaned updates
            transform.DOKill();
        }
    }
}
