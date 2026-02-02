using UnityEngine;

namespace Valari.WhackAMole.Data
{
    [CreateAssetMenu(menuName = "WhackAMole/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Hex Grid Settings")]
        public int rows = 4;
        public int columns = 5;
        public float cellRadius = 0.5f;
        public float gap = 0.1f;
        
        [Header("Mole Spawn Settings")]
        public int moleCount = 1;
        public float minSpawnInterval = 0.75f;
        public float maxSpawnInterval = 2.0f;

        [Header("Mole Movement Settings")]
        public float moleDownOffsetY = -0.25f;
        public float moleUpOffsetY = 0.0f;
        public float moleVisibleDuration = 1.0f;
        public float moleRiseSpeed = 1.0f;
        public float moleFallSpeed = 1.5f;
    }
}
