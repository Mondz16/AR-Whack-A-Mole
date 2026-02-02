# Progressive Difficulty System

This document describes the progressive difficulty system implemented for the AR Whack-A-Mole game.

## Overview

The progressive difficulty system automatically increases the game's challenge as the player progresses, creating a more engaging and dynamic gameplay experience. The difficulty increases based on time elapsed and player performance.

## Components

### 1. DifficultyManager
**Location**: `Assets/Scripts/Systems/DifficultyManager.cs`

The central system that manages difficulty progression and calculates difficulty parameters.

**Key Features**:
- Tracks game time and player performance (moles hit, bombs hit)
- Calculates difficulty level based on time intervals
- Provides adaptive difficulty adjustment (can decrease if player struggles)
- Exposes current difficulty parameters to other systems

**Events**:
- `OnDifficultyLevelChanged`: Fired when difficulty level changes
- `OnDifficultyParametersChanged`: Fired when difficulty parameters are updated

### 2. GameSetting (Updated)
**Location**: `Assets/Scripts/SO/GameSetting.cs`

Extended the existing GameSetting ScriptableObject with progressive difficulty parameters.

**New Parameters**:
- **Difficulty Progression**: Time intervals, max level, decrease threshold
- **Mole Count Scaling**: How many additional moles spawn per level
- **Spawn Interval Scaling**: How much faster moles spawn per level
- **Mole Visibility Scaling**: How much shorter moles stay visible per level
- **Mole Speed Scaling**: How much faster moles move per level
- **Bomb Scaling**: How much more likely bombs spawn per level
- **Score Scaling**: Score multiplier increase per level
- **Lifeline Scaling**: Lifeline drain and gain adjustments per level

### 3. Updated Systems

#### MoleManager
- Uses difficulty-based parameters for mole spawning
- Responds to difficulty changes and updates all spawners
- Implements difficulty-based spawn intervals and mole counts

#### MoleController & BombController
- Accept difficulty parameters for movement speed and visibility duration
- Maintain backward compatibility with default parameters

#### ScoreSystem
- Uses difficulty-based base score values
- Higher difficulty levels provide more points per mole

#### LifelineSystem
- Uses difficulty-based lifeline drain rates
- Uses difficulty-based lifeline gain per mole hit

## Difficulty Progression

### Level Calculation
Difficulty levels increase based on:
1. **Time-based progression**: Every 30 seconds (configurable)
2. **Performance-based adjustment**: Can decrease if player struggles with bombs

### Scaling Examples
- **Level 1**: 1 mole, 0.75-2.0s spawn interval, 2.0s visibility
- **Level 5**: 5 moles, 0.35-1.6s spawn interval, 1.6s visibility
- **Level 10**: 5 moles, 0.1-1.1s spawn interval, 1.1s visibility

## Configuration

### GameSetting Parameters
```csharp
// Difficulty Progression
difficultyTimeInterval = 30f;        // Seconds between level increases
maxDifficultyLevel = 10;             // Maximum difficulty level
difficultyDecreaseThreshold = 0.3f;  // Bomb hit ratio to decrease difficulty

// Mole Count Scaling
moleCountIncreasePerLevel = 1;       // Additional moles per level
maxMoleCount = 5;                    // Maximum moles at once

// Spawn Interval Scaling
spawnIntervalDecreasePerLevel = 0.1f; // Seconds faster per level
minSpawnIntervalLimit = 0.1f;        // Minimum spawn interval

// Mole Visibility Scaling
moleVisibleDurationDecreasePerLevel = 0.1f; // Seconds shorter per level
minMoleVisibleDuration = 0.3f;       // Minimum visibility time

// Mole Speed Scaling
moleSpeedIncreasePerLevel = 0.2f;    // Speed multiplier per level

// Bomb Scaling
bombSpawnChanceIncreasePerLevel = 0.05f; // Additional bomb chance per level
maxBombSpawnChance = 0.6f;           // Maximum bomb spawn chance

// Score Scaling
scoreMultiplierPerLevel = 0.2f;      // Score multiplier per level

// Lifeline Scaling
lifelineDrainIncreasePerLevel = 2f;  // Additional drain per level
lifelineGainIncreasePerLevel = 5f;   // Additional gain per level
```

## Usage

### Setting Up DifficultyManager
1. Add the DifficultyManager component to a GameObject in your scene
2. Assign the GameSetting ScriptableObject to the `gameSettings` field
3. The system will automatically initialize and start tracking difficulty

### UI Integration
Use the `DifficultyDisplay` component to show current difficulty level:
1. Add the component to a UI GameObject
2. Assign Text and/or Slider components to display difficulty
3. The component will automatically update when difficulty changes

### Custom Difficulty Parameters
Access current difficulty parameters through:
```csharp
var difficulty = DifficultyManager.Instance.CurrentDifficulty;
int moleCount = difficulty.moleCount;
float spawnInterval = difficulty.minSpawnInterval;
```

## Events

### DifficultyManager Events
```csharp
// Subscribe to difficulty level changes
DifficultyManager.Instance.OnDifficultyLevelChanged += (level) => {
    Debug.Log($"Difficulty increased to level {level}");
};

// Subscribe to parameter changes
DifficultyManager.Instance.OnDifficultyParametersChanged += (parameters) => {
    // Update game systems with new parameters
};
```

## Performance Considerations

- Difficulty calculations are performed in Update() but only when the game is active
- Parameter updates are event-driven to minimize unnecessary calculations
- Difficulty level changes are throttled to prevent rapid fluctuations

## Future Enhancements

Potential improvements to consider:
1. **Player Skill Assessment**: More sophisticated difficulty adjustment based on hit accuracy
2. **Difficulty Presets**: Different difficulty curves for different player types
3. **Adaptive AI**: Difficulty that adjusts based on player behavior patterns
4. **Visual Feedback**: More prominent difficulty level indicators
5. **Difficulty Rewards**: Special bonuses for reaching higher difficulty levels
