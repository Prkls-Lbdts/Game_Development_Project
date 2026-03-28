# Game Development Project
This repository features a collection of three technical prototypes developed in Unity, designed to showcase core gameplay systems and physics-based interactions. The primary goal of these exercises is to implement robust character controllers and combat mechanics, prioritizing logic and functionality over art direction and visual assets.

## Visuals and Assets:
- Functional UI elements (HUD basics, pause menus)
- Essential 2D/3D assets to define platforms, targets, and boundaries.
- Clear visual feedback for mechanics (e.g. bullet impacts or jump animations).

Basic visual assets, including enemy FOV and player shields, were created using **Blender**.

<ins>***NOTE:***</ins> The art direction is kept at a foundational level to maintain focus on high-performance code and physics accuracy.


## Project Exercises:
- **Unity 1:** This is a single-level 3D First-Person Shooter game that implements the basic physics mechanisms such as player jump and projectile throwing and enemy basic AI for moving and attacking. The player is moving using WASD keys and he attacks with mouse click. In this game, the player has no specific purpose because it was made so I can practice on game development basics.
- **Unity 2:** This is a single-level 2D Platformer game in which the player must arrive at the end point of the level. In this game, the player is a stickman with basic movement and jump funtions and the purpose is to pass through multiple obstacles and enemies to complete the level. This game also includes a pause menu with basic choices as well as difficulty adjustment. For this game I created animations clips using sprite sheets and I configure the time they play with animator component.
- **Unity 3:** This is a multi-level 3D Third-Person Shooter game and it's basicaly an extension of the first game. The game consists of three levels and in each of them the player has an objective that appears on the top of the screen. In the game there are also some collectibles(ore, health, energy, keys) that the player can obtain and use through the inventory menu. The controls of the game are the following:
  - The movement of the player is performed by clicking a point on the screen.
  - Shift: Walk/Run Toggle
  - Esc: Game Settings Menu
  - M: Player Inventory Menu
  - C: Door Open/Close
  - 1: Throw Projectile
  - 2: Shield 
  - 3: Dash


## Project Overview
### Unity 1: 3D First-Person Shooter (Basics)
A single-level 3D FPS designed to explore fundamental game development concepts. This project served as a sandbox for implementing physics-based mechanics and core gameplay loops.
- Mechanics: WASD movement, mouse-click combat, player jumping, and projectile physics.
- AI: Basic enemy behavior, including pathfinding and attacking.
- Goal: Technical practice on Unity's 3D engine and physics system.
<br></br>

### Unity 2: 2D Stickman Platformer
A classic 2D platforming experience focused on level design and animation workflows.
- Gameplay: Navigate a stickman through various obstacles and enemies to reach the finish line.
- Technical Features: Custom animation clips created via Sprite Sheets.
  - State management using the Unity Animator component.
  - UI implementation with a functional Pause Menu and difficulty settings.
<br></br>

### Unity 3: Advanced 3D Third-Person Shooter
An evolution of the first project, this multi-level TPS introduces more complex systems, including inventory management and objective-based gameplay.
- Structure: Features three distinct levels, each with specific on-screen objectives.
- Systems:
  - Inventory & Collectibles: Includes a system for gathering resources (Ore, Health, Energy, Keys).
  - Point-and-Click Movement: Dynamic player navigation via screen clicks.
- Controls:
  - Shift: Toggle Walk/Run
  - M: Open Inventory | Esc: Settings
  - C: Interact (Open/Close Doors)
  - 1, 2, 3: Skills (Projectile, Shield, Dash)
