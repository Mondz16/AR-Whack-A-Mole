using UnityEngine;

namespace Valari.WhackAMole.SO
{
    [CreateAssetMenu(fileName = "GameSettingSO", menuName = "GameSettingSO", order = 0)]
    public class GameSetting : ScriptableObject
    {
        public int rows = 4;
        public int columns = 5;
        public float cellRadius = 0.5f;
        public float gap = 0.1f;
        public int moleCount = 1;
        public float minSpawnInterval = 0.75f;
        public float maxSpawnInterval = 2.0f;

        public float moleDownOffsetY = -0.25f;
        public float moleUpOffsetY = 0.0f;
        public float moleVisibleDuration = 1.0f;
        public float moleRiseSpeed = 1.0f;
        public float moleFallSpeed = 1.5f;
        
        [Header("Scoring Settings")]
        public int baseScorePerMole = 10;
        public float multiplierDuration = 2.0f;
        public float multiplierIncrease = 0.1f;
        public float maxMultiplier = 5.0f;

        [Header("Lifeline Settings")]
        public float maxLifeline = 100f;
        public float lifelineDrainRate = 5f; // per second
        public float lifelineGainPerMole = 15f;
        public float minLifeline = 0f;

        [Header("Bomb Settings")]
        public float bombSpawnChance = 0.2f; // 20% chance to spawn bomb instead of mole
        public int bombScorePenalty = -20; // Score penalty for hitting bomb
        public float bombLifelinePenalty = -30f; // Lifeline penalty for hitting bomb

        [Header("Progressive Difficulty Settings")]
        [Tooltip("Time interval in seconds between difficulty level increases")]
        public float difficultyTimeInterval = 30f;
        [Tooltip("Maximum difficulty level the game can reach")]
        public int maxDifficultyLevel = 10;
        [Tooltip("Threshold for bomb hit ratio to decrease difficulty (0-1)")]
        public float difficultyDecreaseThreshold = 0.3f;
        
        [Header("Mole Count Scaling")]
        [Tooltip("How many additional moles spawn per difficulty level")]
        public int moleCountIncreasePerLevel = 1;
        [Tooltip("Maximum number of moles that can spawn at once")]
        public int maxMoleCount = 5;
        
        [Header("Spawn Interval Scaling")]
        [Tooltip("How much faster moles spawn per difficulty level (in seconds)")]
        public float spawnIntervalDecreasePerLevel = 0.1f;
        [Tooltip("Minimum spawn interval limit (cannot go below this)")]
        public float minSpawnIntervalLimit = 0.1f;
        
        [Header("Mole Visibility Scaling")]
        [Tooltip("How much shorter moles stay visible per difficulty level (in seconds)")]
        public float moleVisibleDurationDecreasePerLevel = 0.1f;
        [Tooltip("Minimum time moles stay visible (cannot go below this)")]
        public float minMoleVisibleDuration = 0.3f;
        
        [Header("Mole Speed Scaling")]
        [Tooltip("How much faster moles move per difficulty level")]
        public float moleSpeedIncreasePerLevel = 0.2f;
        
        [Header("Bomb Scaling")]
        [Tooltip("How much more likely bombs spawn per difficulty level")]
        public float bombSpawnChanceIncreasePerLevel = 0.05f;
        [Tooltip("Maximum bomb spawn chance (cannot exceed this)")]
        public float maxBombSpawnChance = 0.6f;
        
        [Header("Score Scaling")]
        [Tooltip("Score multiplier increase per difficulty level")]
        public float scoreMultiplierPerLevel = 0.2f;
        
        [Header("Lifeline Scaling")]
        [Tooltip("How much faster lifeline drains per difficulty level")]
        public float lifelineDrainIncreasePerLevel = 2f;
        [Tooltip("How much more lifeline gained per mole per difficulty level")]
        public float lifelineGainIncreasePerLevel = 5f;
    }
}