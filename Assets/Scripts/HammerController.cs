using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Valari.WhackAMole.Interface;
using DG.Tweening;

namespace Valari.WhackAMole.Controller
{
    public class HammerController : MonoBehaviour
    {
        [Header("Input & Targeting")]
        public Camera inputCamera;
        public LayerMask moleLayerMask = ~0; // default to everything; set in inspector for precision
        public float maxRayDistance = 100f;
        [Tooltip("Allow left mouse button in editor/standalone for testing.")]
        public bool allowEditorMouse = true;

        [Header("Visual Feedback")]
        [SerializeField] private GameObject hammerModelPrefab;
        [SerializeField] private float hammerScale = 1f;
        [SerializeField] private float hammerDuration = 0.3f;
        [SerializeField] private float hammerHeight = 0.5f;
        [SerializeField] private Ease hammerEase = Ease.OutBounce;
        [SerializeField] private bool rotateHammer = true;
        [SerializeField] private float rotationAmount = 360f;
        [SerializeField] private int poolSize = 3;

        private GameObject[] hammerPool;
        private bool[] hammerInUse;
        private int currentPoolIndex = 0;
        private Transform _mainCamera;

        void Awake()
        {
            if (inputCamera == null)
            {
                inputCamera = Camera.main;
            }
            if (inputCamera != null) _mainCamera = inputCamera.transform;
            
            InitializeHammerPool();
        }

        private void InitializeHammerPool()
        {
            if (hammerModelPrefab == null) return;

            hammerPool = new GameObject[poolSize];
            hammerInUse = new bool[poolSize];

            for (int i = 0; i < poolSize; i++)
            {
                hammerPool[i] = Instantiate(hammerModelPrefab);
                hammerPool[i].SetActive(false);
                hammerInUse[i] = false;
            }
        }

        void Update()
        {
            // Touch input (New Input System)
            var touchscreen = Touchscreen.current;
            if (touchscreen != null)
            {
                // Only consider primary touch to reduce per-frame work
                var primary = touchscreen.primaryTouch;
                if (primary != null && primary.press.wasPressedThisFrame)
                    TryHitAtScreenPosition(primary.position.ReadValue());
            }

            // Mouse input (for editor/pc testing) - New Input System
            if (allowEditorMouse && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            {
                TryHitAtScreenPosition(Mouse.current.position.ReadValue());
            }
        }

        // Reuse a single RaycastHit to avoid GC and reduce Physics overhead
        private RaycastHit _raycastHit;
        private void TryHitAtScreenPosition(Vector2 screenPosition)
        {
            if (inputCamera == null) return;

            Ray ray = inputCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out _raycastHit, maxRayDistance, moleLayerMask, QueryTriggerInteraction.Collide))
            {
                // Show visual hammer feedback
                ShowHammerVisual(_raycastHit.point, _raycastHit.normal);
                
                if (_raycastHit.transform != null && _raycastHit.transform.TryGetComponent(out IHittable hittable))
                {
                    // Trigger the hit
                    hittable.OnHit(_raycastHit.point);
                }
            }
        }

        private void ShowHammerVisual(Vector3 hitPoint, Vector3 hitNormal)
        {
            if (hammerPool == null || hammerPool.Length == 0) return;

            // Get an available hammer from the pool
            GameObject hammerInstance = GetAvailableHammer();
            if (hammerInstance == null) return;

            // Scale the hammer
            hammerInstance.transform.localScale = Vector3.one * hammerScale;
            
            // Position hammer slightly above the hit point
            Vector3 startPosition = hitPoint + hitNormal * 0.1f + Vector3.up * hammerHeight;
            Vector3 endPosition = hitPoint + hitNormal * 0.05f;
            
            // Set initial position and face the camera before activation
            hammerInstance.transform.position = startPosition;
            FaceCameraY(hammerInstance.transform);
            hammerInstance.SetActive(true);

            // Animate hammer coming down
            Sequence hammerSequence = DOTween.Sequence();
            
            // Move hammer down with bounce effect
            hammerSequence.Append(hammerInstance.transform.DOMove(endPosition, hammerDuration * 0.7f)
                .SetEase(hammerEase));
            
            // Add rotation if enabled
            if (rotateHammer)
            {
                hammerSequence.Join(hammerInstance.transform.DOLocalRotate(
                    new Vector3(rotationAmount, 0f, 0f), hammerDuration, RotateMode.LocalAxisAdd));
            }
            
            // Scale animation for impact effect
            hammerSequence.Join(hammerInstance.transform.DOScale(Vector3.one * hammerScale * 1.2f, hammerDuration * 0.3f)
                .SetEase(Ease.OutQuad)
                .SetLoops(2, LoopType.Yoyo));
            
            // Keep facing camera while animating (throttled)
            float nextFace = 0f;
            const float faceInterval = 0.05f;
            hammerSequence.OnUpdate(() => {
                if (hammerInstance == null || !hammerInstance.activeSelf) return;
                if (Time.unscaledTime >= nextFace)
                {
                    FaceCameraY(hammerInstance.transform);
                    nextFace = Time.unscaledTime + faceInterval;
                }
            });

            // Return hammer to pool after animation
            hammerSequence.OnComplete(() => {
                ReturnHammerToPool(hammerInstance);
            });
        }

        private GameObject GetAvailableHammer()
        {
            // Find an available hammer in the pool
            for (int i = 0; i < poolSize; i++)
            {
                int index = (currentPoolIndex + i) % poolSize;
                if (!hammerInUse[index])
                {
                    hammerInUse[index] = true;
                    currentPoolIndex = (index + 1) % poolSize;
                    return hammerPool[index];
                }
            }
            
            // If no hammer is available, use the next one in rotation
            int fallbackIndex = currentPoolIndex % poolSize;
            hammerInUse[fallbackIndex] = true;
            currentPoolIndex = (fallbackIndex + 1) % poolSize;
            return hammerPool[fallbackIndex];
        }

        private void ReturnHammerToPool(GameObject hammer)
        {
            if (hammer == null) return;

            // Find the hammer in the pool and mark it as available
            for (int i = 0; i < poolSize; i++)
            {
                if (hammerPool[i] == hammer)
                {
                    hammerInUse[i] = false;
                    hammer.SetActive(false);
                    break;
                }
            }
        }        
        
        private void FaceCameraY(Transform t)
        {
            if (_mainCamera == null)
            {
                if (inputCamera == null && Camera.main != null) inputCamera = Camera.main;
                if (inputCamera != null) _mainCamera = inputCamera.transform;
            }
            if (_mainCamera == null) return;

            Vector3 dir = _mainCamera.position - t.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.000001f)
                t.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
    }
}


