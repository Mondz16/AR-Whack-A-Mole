# Audio Manager System

This document explains how to set up and use the Audio Manager system for the AR Whack-A-Mole game.

## Overview

The Audio Manager system provides comprehensive audio management including:
- Background Music (BGM) with automatic state-based switching
- Sound Effects (SFX) for game events
- Volume controls and mute functionality
- Smooth audio transitions with fade effects

## Components

### 1. AudioManager.cs
The main audio management script that handles all audio functionality.

**Features:**
- Singleton pattern for easy access
- Automatic BGM switching based on game state
- SFX playback for various game events
- Volume controls for BGM and SFX
- Fade transitions between audio clips
- Pause/Resume functionality

**Required Audio Clips:**
- `preGameBGM`: Background music for the pre-game state
- `playingBGM`: Background music during gameplay
- `whackSFX`: Sound effect when hitting a mole
- `bombSFX`: Sound effect when hitting a bomb
- `multiplierIncreaseSFX`: Sound effect when multiplier increases
- `buttonSFX`: Sound effect for UI button interactions

### 2. ButtonAudioHandler.cs
Handles audio for UI button interactions.

**Usage:**
- Attach this script to any UI Button
- Automatically plays button SFX on click
- Optional hover sound support

### 3. AudioSettings.cs
Provides UI controls for audio settings.

**Features:**
- Master volume control
- BGM volume control
- SFX volume control
- BGM mute toggle
- SFX mute toggle

## Setup Instructions

### 1. Create AudioManager GameObject

1. Create an empty GameObject in your scene
2. Name it "AudioManager"
3. Add the `AudioManager` script to it
4. Assign the required audio clips in the inspector
5. Configure volume levels and fade settings

### 2. Configure Audio Sources

The AudioManager will automatically create AudioSource components if not assigned:
- **BGM Source**: For background music (loops, doesn't play on awake)
- **SFX Source**: For sound effects (doesn't loop, doesn't play on awake)

### 3. Add Audio Clips

Assign the following audio clips in the AudioManager inspector:

**Background Music:**
- Pre Game BGM: Music for the main menu/pre-game state
- Playing BGM: Music during active gameplay

**Sound Effects:**
- Whack SFX: Sound when hitting a mole
- Bomb SFX: Sound when hitting a bomb
- Multiplier Increase SFX: Sound when score multiplier increases
- Button SFX: Sound for UI button interactions

### 4. Setup UI Audio Controls (Optional)

1. Create UI sliders and toggles for audio controls
2. Add the `AudioSettings` script to a GameObject
3. Assign the UI elements to the corresponding fields
4. The script will automatically handle the audio control functionality

### 5. Setup Button Audio (Optional)

1. For any UI Button that should play sound:
   - Add the `ButtonAudioHandler` script
   - Configure whether to play on click and/or hover
   - The script will automatically handle audio playback

## Integration

The AudioManager is automatically integrated with the existing game systems:

### Game State Integration
- **PreGame**: Plays pre-game BGM
- **Playing**: Plays gameplay BGM
- **Ended**: Stops BGM
- **Paused**: Pauses/resumes BGM

### Game Event Integration
- **Mole Hit**: Plays whack SFX
- **Bomb Hit**: Plays bomb SFX
- **Score Multiplier Increase**: Plays multiplier increase SFX
- **Button Interactions**: Plays button SFX (when ButtonAudioHandler is used)

## API Reference

### AudioManager Public Methods

```csharp
// BGM Control
void PlayPreGameBGM()
void PlayPlayingBGM()
void StopBGM()
void PauseBGM()
void ResumeBGM()

// SFX Control
void PlayWhackSFX()
void PlayBombSFX()
void PlayMultiplierIncreaseSFX()
void PlayButtonSFX()
void PlaySFX(AudioClip clip)

// Volume Control
void SetBGMVolume(float volume)
void SetSFXVolume(float volume)
void SetMasterVolume(float volume)
void ToggleBGM()
void ToggleSFX()

// Properties
bool IsBGMMuted { get; }
bool IsSFXMuted { get; }
float BGMVolume { get; }
float SFXVolume { get; }
```

### ButtonAudioHandler Public Methods

```csharp
void PlayButtonSFX()
void OnButtonHover()
```

### AudioSettings Public Methods

```csharp
void ToggleBGM()
void ToggleSFX()
```

## Configuration

### AudioManager Inspector Settings

- **BGM Volume**: Volume level for background music (0-1)
- **SFX Volume**: Volume level for sound effects (0-1)
- **Mute BGM**: Toggle to mute background music
- **Mute SFX**: Toggle to mute sound effects
- **Fade Time**: Duration for audio transitions (seconds)

### ButtonAudioHandler Inspector Settings

- **Play On Click**: Play SFX when button is clicked
- **Play On Hover**: Play SFX when button is hovered

## Best Practices

1. **Audio File Formats**: Use compressed formats (MP3, OGG) for BGM and uncompressed (WAV) for short SFX
2. **Volume Levels**: Keep BGM at 70% and SFX at 80% of master volume for good balance
3. **Fade Times**: Use 1-2 second fade times for smooth transitions
4. **Performance**: The AudioManager uses object pooling for SFX to prevent audio source spam
5. **Memory**: Preload frequently used audio clips to avoid loading delays

## Troubleshooting

### Common Issues

1. **No Audio Playing**: Check if AudioManager is in the scene and audio clips are assigned
2. **SFX Not Playing**: Verify the AudioManager instance is not null before calling SFX methods
3. **BGM Not Switching**: Ensure game state events are properly triggered
4. **Volume Not Working**: Check if UI elements are properly connected to AudioSettings script

### Debug Tips

- Use the AudioManager's public properties to check current state
- Enable debug logs in the AudioManager for troubleshooting
- Test audio in the Unity editor before building
- Verify audio clips are not null in the inspector

## Example Usage

```csharp
// Play a custom SFX
AudioManager.Instance.PlaySFX(myCustomClip);

// Change BGM volume
AudioManager.Instance.SetBGMVolume(0.5f);

// Toggle BGM mute
AudioManager.Instance.ToggleBGM();

// Check if BGM is muted
if (AudioManager.Instance.IsBGMMuted)
{
    // Handle muted state
}
```

This audio system provides a complete solution for managing all audio in your AR Whack-A-Mole game with minimal setup required.

