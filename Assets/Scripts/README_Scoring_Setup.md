# Scoring and Lifeline System Setup Guide

## Overview
I've implemented a comprehensive scoring and lifeline system for your AR Whack-A-Mole game with the following features:

### Scoring System
- **Base Score**: Configurable points per mole hit
- **Multiplier System**: Increases with consecutive hits, resets after delay
- **Multiplier Duration**: Time before multiplier resets to 1x
- **Max Multiplier**: Cap on how high the multiplier can go

### Lifeline System
- **Lifeline Draining**: Slowly decreases over time
- **Lifeline Gain**: Increases when hitting moles
- **Game Over**: Triggers when lifeline reaches 0
- **Visual Feedback**: Slider and percentage display

## Setup Instructions

### 1. Create GameSettings Asset
1. Right-click in Project window
2. Create → WhackAMole → GameSettings
3. Name it "GameSettings" and place in Assets folder
4. Configure values in inspector:
   - **Scoring Settings**: baseScorePerMole, multiplierDuration, multiplierIncrease, maxMultiplier
   - **Lifeline Settings**: maxLifeline, lifelineDrainRate, lifelineGainPerMole

### 2. Add Systems to Scene
1. Create empty GameObjects for each system:
   - "ScoreSystem" → Add ScoreSystem component
   - "LifelineSystem" → Add LifelineSystem component
2. Assign the GameSettings asset to both components

### 3. Update UI Elements
Add these UI elements to your In-Game panel:
- **Score Text**: TMP_Text component for displaying current score
- **Multiplier Text**: TMP_Text component for displaying current multiplier
- **Lifeline Slider**: Slider component for visual lifeline bar
- **Lifeline Text**: TMP_Text component for lifeline percentage
- **Final Score Text**: TMP_Text component for post-game score display

### 4. Connect UI References
In UIManager inspector, assign:
- _scoreText → Your score text component
- _multiplierText → Your multiplier text component
- _lifelineSlider → Your lifeline slider component
- _lifelineText → Your lifeline text component
- _finalScoreText → Your final score text component

### 5. Game Flow Integration
The systems automatically integrate with your existing game flow:
- **Game Start**: Resets score and lifeline to full
- **Mole Hit**: Triggers scoring and lifeline gain
- **Game End**: Shows final score when lifeline depletes
- **Game Reset**: Use GameManager.ResetGame() to restart

## Key Features

### Multiplier System
- Starts at 1x when first mole is hit
- Increases by configured amount with each hit
- Resets to 1x after configured delay without hits
- Capped at maximum multiplier value

### Lifeline System
- Drains continuously while game is active
- Gains lifeline when hitting moles
- Automatically ends game when depleted
- Visual feedback through slider and text

### Event-Driven Architecture
- Systems communicate through events
- Easy to extend with additional features
- Clean separation of concerns
- Testable and maintainable code

## Customization

### Adjusting Difficulty
- **Easier**: Increase lifelineGainPerMole, decrease lifelineDrainRate
- **Harder**: Decrease lifelineGainPerMole, increase lifelineDrainRate
- **More Rewarding**: Increase baseScorePerMole, multiplierIncrease
- **Longer Multipliers**: Increase multiplierDuration

### Adding Features
- **Combo System**: Subscribe to OnMoleHit events
- **Power-ups**: Modify lifeline gain or score values
- **Achievements**: Track score milestones
- **Sound Effects**: Subscribe to system events

## Troubleshooting

### Common Issues
1. **Systems not working**: Ensure GameSettings is assigned to both systems
2. **UI not updating**: Check that UI references are properly assigned
3. **Game not ending**: Verify lifeline system is active during gameplay
4. **Score not resetting**: Call GameManager.ResetGame() when starting new game

### Debug Tips
- Use GameManager buttons to test game states
- Check console for missing component warnings
- Verify event subscriptions in OnEnable/OnDisable
- Test multiplier timing with different duration values
