# Devasura

## Project Summary

Devasura is a 2D fighting game developed in Unity, inspired by mythological battles between characters like Indra and Ravana. The game features character selection, dynamic fight scenes, health management, and an end-game UI system. It demonstrates core Unity concepts such as singleton patterns, scene management, UI linking, and persistent game objects.

This project serves as a foundation for a complete fighting game, including:
- Character selection screen
- Real-time combat with health bars
- End-match results display
- Replay functionality
- Navigation between menus

## Features

- **Singleton GameManager**: Centralized management for game state, ensuring only one instance exists across scenes.
- **Character Selection**: Choose between characters like Indra and Ravana.
- **Fight Scene**: Engage in battles with weapon hitboxes, health damage, and camera following.
- **End-Game UI**: Displays winner, with options to replay or return to main menu.
- **Persistent Canvas Linking**: Dynamically links UI elements to the GameManager for seamless transitions.
- **Scene Management**: Handles loading between MainMenu, CharacterSelect, and FightScene.
- **Health and Damage System**: Tracks player health with visual bars and damage calculations.
- **Input System**: Supports player controls for movement, attacks, and interactions.

## Requirements

- Unity 2021.3 or later
- Unity Input System package
- TextMesh Pro package
- Universal Render Pipeline (URP) for rendering

## Installation

1. **Clone the Repository**:
   ```
   git clone https://github.com/vigneshwar-balakrishnan/Devasura.git
   cd Devasura
   ```

2. **Open in Unity**:
   - Launch Unity Hub.
   - Add the cloned project folder.
   - Open the project in Unity Editor.

3. **Install Dependencies**:
   - Go to Window > Package Manager.
   - Ensure the following packages are installed:
     - Input System
     - TextMesh Pro
     - Universal RP

4. **Build Settings**:
   - Set the target platform (e.g., PC, Mac, Linux Standalone).
   - Ensure scenes are added to Build Settings in order: MainMenu, CharacterSelect, FightScene.

## Usage

1. **Run the Game**:
   - Press Play in Unity Editor or build and run the executable.

2. **Gameplay Flow**:
   - **Main Menu**: Start the game or exit.
   - **Character Select**: Choose your fighter.
   - **Fight Scene**: Battle until one player's health reaches zero.
   - **End Game**: View results and choose to replay or go back to menu.

3. **Controls** (Default Input System):
   - Player 1: WASD for movement, Space for attack.
   - Player 2: Arrow keys for movement, Enter for attack.
   - Adjust in Project Settings > Input System Package.

## Project Structure

```
Assets/
├── Scripts/
│   ├── GameManager.cs          # Singleton for game logic
│   ├── GameFlowManager.cs      # Handles scene transitions
│   ├── FighterController.cs    # Player movement and attacks
│   ├── HealthAndDamage.cs      # Health management
│   ├── HealthBarUI.cs          # UI for health bars
│   ├── FightingCamera.cs       # Camera follow logic
│   ├── WeaponHitbox.cs         # Attack hit detection
│   ├── LinkEndGameCanvas.cs    # Links end-game UI
│   ├── LinkEndGameButtons.cs   # Button handlers for end-game
│   ├── LinkSelectionButton.cs  # Character selection
│   └── LinkStart.cs            # Main menu start button
├── Scenes/
│   ├── MainMenu.unity
│   ├── CharacterSelect.unity
│   └── FightScene.unity
├── Materials/                  # Character and environment materials
├── Sprites/                    # UI and game sprites
├── Characters/                 # 3D models and animations
├── Weapons/                    # Weapon assets
├── Settings/                   # Render pipeline settings
├── TextMesh Pro/               # TMP resources
└── TutorialInfo/               # Learning resources
```

## Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository.
2. Create a new branch for your feature: `git checkout -b feature-name`.
3. Make your changes and commit: `git commit -m 'Add feature'`.
4. Push to the branch: `git push origin feature-name`.
5. Submit a pull request.

Ensure code follows Unity best practices and includes comments.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- Inspired by classic fighting games and Hindu mythology.
- Uses Unity's built-in systems and packages.
- Special thanks to the Unity community for tutorials and assets.