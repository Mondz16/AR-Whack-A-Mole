using System.Collections;
using UnityEngine;
using System;
using UnityEngine.Serialization;
using Valari.WhackAMole.Interface;
using Valari.WhackAMole.Manager;
using Valari.WhackAMole.SO;
using Valari.WhackAMole.Systems;
using DG.Tweening;
using Valari.WhackAMole.Audio;

namespace Valari.WhackAMole.Controller
{
    public class MoleController : MonoBehaviour, IHittable
    {
        [Header("Pop Settings")] [SerializeField]
        private GameSetting _gameSettingSO;

        [Header("Masking Settings")]
        [SerializeField] private Renderer moleRenderer;
        [SerializeField] private string maskHeightProperty = "_MaskHeight";
        [SerializeField] private float maskHeightUp = 1f;
        [SerializeField] private float maskHeightDown = -1f;

        private static readonly int MaskHeightId = Shader.PropertyToID("_MaskHeight");

        private Vector3 baseLocalPosition;
        private Vector3 initialBaseLocalPosition;
        private MaterialPropertyBlock _maskBlock;
        public bool IsRunning;
        private Transform _mainCamera;
        private float _cachedMaskHeight;

        void Awake()
        {
            initialBaseLocalPosition = transform.localPosition;
            baseLocalPosition = initialBaseLocalPosition;
            transform.localPosition = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);

            if (moleRenderer != null)
            {
                _maskBlock = new MaterialPropertyBlock();
                _cachedMaskHeight = maskHeightDown;
                SetMaskHeight(maskHeightDown);
            }

            var cam = Camera.main;
            if (cam != null) _mainCamera = cam.transform;
            FaceCameraY();
        }

        public void ShowMole(DifficultyParameters difficulty)
        {
            if (!IsRunning)
            {
                StartCoroutine(PopRoutine(difficulty));
            }
        }

        public void ShowMole()
        {
            // Fallback to default difficulty if none provided
            var defaultDifficulty = new DifficultyParameters
            {
                moleVisibleDuration = _gameSettingSO.moleVisibleDuration,
                moleRiseSpeed = _gameSettingSO.moleRiseSpeed,
                moleFallSpeed = _gameSettingSO.moleFallSpeed
            };
            ShowMole(defaultDifficulty);
        }

        private IEnumerator PopRoutine(DifficultyParameters difficulty)
        {
            IsRunning = true;

            FaceCameraY();

            Vector3 upPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleUpOffsetY, 0f);
            Vector3 downPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);

            // Rise with InElastic easing - animate both position and mask
            Tween riseTween = transform.DOLocalMove(upPos, difficulty.moleRiseSpeed)
                .SetEase(Ease.InElastic);
            Tween maskRiseTween = DOTween.To(() => GetMaskHeight(), x => SetMaskHeight(x), maskHeightUp, difficulty.moleRiseSpeed)
                .SetEase(Ease.InElastic);
            
            yield return riseTween.WaitForCompletion();
            yield return maskRiseTween.WaitForCompletion();

            // Stay visible
            yield return new WaitForSeconds(Mathf.Max(0f, difficulty.moleVisibleDuration));

            // Fall with OutElastic easing - animate both position and mask
            Tween fallTween = transform.DOLocalMove(downPos, difficulty.moleFallSpeed)
                .SetEase(Ease.OutElastic);
            Tween maskFallTween = DOTween.To(() => GetMaskHeight(), x => SetMaskHeight(x), maskHeightDown, difficulty.moleFallSpeed)
                .SetEase(Ease.OutElastic);
            
            yield return fallTween.WaitForCompletion();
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
            FXPool.Instance.Get(transform.position, transform.rotation);
            StopAllCoroutines();
            
            // Immediately move to down position and reset mask
            Vector3 downPos = baseLocalPosition + new Vector3(0f, _gameSettingSO.moleDownOffsetY, 0f);
            transform.localPosition = downPos;
            SetMaskHeight(maskHeightDown);
            IsRunning = false;
            gameObject.SetActive(false);
        }

        [ContextMenu("Mole/Force Hide Now")]
        private void CM_ForceHide()
        {
            ForceHide();
        }

        private void SetMaskHeight(float height)
        {
            if (moleRenderer == null || _maskBlock == null) return;
            _cachedMaskHeight = height;
            _maskBlock.SetFloat(MaskHeightId, height);
            moleRenderer.SetPropertyBlock(_maskBlock);
        }

        private float GetMaskHeight()
        {
            return _cachedMaskHeight;
        }
        
        private void FaceCameraY()
        {
            if (_mainCamera == null && Camera.main != null) _mainCamera = Camera.main.transform;
            if (_mainCamera == null) return;

            Vector3 dir = _mainCamera.position - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.000001f)
                transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);
        }

        public void OnHit(Vector3 hitPoint)
        {
            ScoreSystem.Instance.OnMoleHit();
            LifelineSystem.Instance.OnMoleHit();
            
            // Play whack SFX
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWhackSFX();
            }
            
            // Notify difficulty manager
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnMoleHit();
            }
            
            ForceHide();
        }

        // Throttle camera-facing to reduce per-frame cost on mobile
        private float _nextFaceCameraTime;
        private const float FaceInterval = 0.1f; // ~10 FPS for facing updates on mobile
        void LateUpdate()
        {
            if (!IsRunning || !gameObject.activeInHierarchy) return;
            if (_mainCamera == null && Camera.main != null) _mainCamera = Camera.main.transform;
            if (_mainCamera == null) return;
            if (Time.unscaledTime < _nextFaceCameraTime) return;
            _nextFaceCameraTime = Time.unscaledTime + FaceInterval;
            FaceCameraY();
        }
    }
}