# Dodge Game

This is a simple 2D arcade-style game where the player controls a green square and must avoid enemies while surviving as long as possible.

The game starts in a menu where the available options are displayed.

## Menu Controls
- P → Play Game
- H → High Scores
- ESC → Quit

## High Scores
The High Scores screen displays the top 10 scores stored locally.

- M → Return to Menu

## Gameplay

When starting a game:
- The player controls a green square using WASD
- SPACE activates an invincibility ability (2 seconds)
- Enemies spawn and must be avoided

## Scoring
- The player gains score over time while alive
- Bonus score is awarded for successful dodges using the ability

## Game Over
When the player loses:
- Final score is printed to the console
- The game returns to the main menu

## Notes
This project uses SixLabors.ImageSharp for image loading and texture handling. It was used for convenience in bitmap font rendering within a local development environment.