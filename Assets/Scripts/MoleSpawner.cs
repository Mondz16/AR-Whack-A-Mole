using DG.Tweening;
using UnityEngine;
using Valari.WhackAMole.Controller;
using Valari.WhackAMole.Systems;

namespace Valari.WhackAMole.Manager
{
    public class MoleSpawner : MonoBehaviour
    {
        [SerializeField] private Vector2 _delayMinMax;
        [SerializeField] private DOTweenAnimation _spawnAnimation;
        [SerializeField] private ParticleSystem _smokeParticleVFX;
        
        [Header("Spawn Settings")]
        public MoleController molePrefab;
        public BombController bombPrefab;

        private MoleController activeMole;
        private BombController activeBomb;
        private DifficultyParameters currentDifficulty;
        public bool IsBusy { get { return (activeMole is { IsRunning: true}) || (activeBomb is { IsRunning: true}); } }
        public MoleController ActiveMole => activeMole;
        public BombController ActiveBomb => activeBomb;

        public void ForceHideIfActive()
        {
            if (activeMole != null && activeMole.gameObject.activeInHierarchy && activeMole.IsRunning)
                activeMole.ForceHide();
            if (activeBomb != null && activeBomb.gameObject.activeInHierarchy && activeBomb.IsRunning)
                activeBomb.ForceHide();
        }

        private void Awake()
        {
            _spawnAnimation.delay = Random.Range(_delayMinMax.x, _delayMinMax.y);
        }

        public void Initialize()
        {
            activeMole = Instantiate(molePrefab, transform);
            activeMole.gameObject.SetActive(false);
            
            if (bombPrefab != null)
            {
                activeBomb = Instantiate(bombPrefab, transform);
                activeBomb.gameObject.SetActive(false);
            }
        }

        public void SpawnMole()
        {
            activeMole.gameObject.SetActive(true);
            activeMole.ShowMole(currentDifficulty);
        }

        public void SpawnBomb()
        {
            if (activeBomb != null)
            {
                activeBomb.gameObject.SetActive(true);
                activeBomb.ShowBomb(currentDifficulty);
            }
        }

        public void UpdateDifficultyParameters(DifficultyParameters newDifficulty)
        {
            currentDifficulty = newDifficulty;
        }
    }
}