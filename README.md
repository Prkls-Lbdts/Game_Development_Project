# Game Development Project
This repository features a collection of three technical prototypes developed in Unity, designed to showcase core gameplay systems and physics-based interactions. The primary goal of these exercises is to implement robust character controllers and combat mechanics, prioritizing logic and functionality over art direction and visual assets.

## Visuals and Assets:
- Functional UI elements (HUD basics, pause menus)
- Essential 2D/3D assets to define platforms, targets, and boundaries.
- Clear visual feedback for mechanics (e.g. bullet impacts or jump animations).

Basic visual assets, including enemy FOV and player shields, were created using **Blender**.

<ins>***NOTE:***</ins> The art direction is kept at a foundational level to maintain focus on high-performance code and physics accuracy.
<br></br>


## Project Overview
### Unity 1: 3D First-Person Shooter (Basics)
A single-level 3D FPS designed to explore fundamental game development concepts. This project served as a sandbox for implementing physics-based mechanics and core gameplay loops.
- **Mechanics:** WASD movement, mouse-click attack with projectile throwing, player jumping and projectile physics.
- **AI:** Basic enemy behavior, including pathfinding and attacking.
- **Goal:** Technical practice on Unity's 3D engine and physics system.
<br></br>

### Unity 2: 2D Stickman Platformer
A classic 2D platforming experience focused on level design, game mechanics and animation workflows.
- **Gameplay:** Navigate a stickman through various obstacles and enemies to reach the finish line.
- **Techical Features:**
  - **Enemy AI:** Implemented basic AI behaviors, including a player detection mechanism.
  - **Level Hazard Design:** Created and integrated various environmental obstacles.
  - **Animation System:** Custom animation clips developed via Sprite Sheets with state management using the Unity Animator component.
  - **UI & Settings:** Functional pause menu and a difficulty configuration system to adjust the gameplay challenge.
<br></br>

### Unity 3: Advanced 3D Third-Person Shooter
An evolution of the initial FPS project, this multi-level TPS introduces complex systems, inventory management, and objective-based gameplay for a complete user experience.
- **Gameplay:** Features three distinct levels, each with specific on-screen objectives.
- **Core Systems:**
  - **Inventory & Collectibles:** Includes a system for gathering resources(Ore, Health, Energy, Keys).
  - **Point-and-Click Movement:** Dynamic player navigation using screen clicks.
- **Audio Integration:** Implemented immersive background soundscapes and specific sound effects for player abilities and interactions.
- **DOTween Integration:** Leveraged the DOTween engine for smoother UI transitions and in-game animations, enhancing the overall game feel.
- **Controls:**
  - **Shift:** Toggle Walk/Run
  - **M:** Open Inventory | **Esc:** Settings
  - **C:** Interact (Open/Close Doors)
  - **1, 2, 3:** Skills (Projectile, Shield, Dash)
