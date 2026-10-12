# Technical Documentation: Strategy Game

This document provides a detailed technical overview of the game's implementation for developers.

---

## Section 1: Control System (Архитектура управления)

This section describes how the player interacts with the game world, selects units, and issues movement orders.

### 1.1. Selection Mechanics (SelectController)
The primary control script is `SelectController`, which implements a "Selection Box" (drag-select) system.

#### Selection Box Logic:
*   **Activation:** The process begins when the **Right Mouse Button (RMB)** is pressed. The starting cursor position in screen coordinates is recorded.
*   **Visualization:** While the button is held, a visual UI cube is created and scaled from the starting point to the current cursor position.
*   **Area Calculation:** The script converts screen coordinates into world coordinates. To ensure the selection box accurately matches the screen area, Y-axis inversion and scaling are applied.
*   **Completion:** Upon releasing the RMB, the script checks which objects fall within the calculated boundaries.

#### Filtering and Conditions:
*   **"Enemy" Tag:** For an object to be selected, it **must** have the `Enemy` tag. Objects without this tag are ignored, even if they are within the selection area.
*   **Selection List:** Selected objects are stored in the `selectedUnits` list. This list is updated every time a new selection is made.

#### Visual Feedback:
For every selected unit, the following elements are activated:
*   **Selection Indicator:** A marker appears under or around the object.
*   **HP Bar:** The health bar becomes visible above the unit, allowing the player to monitor the status of selected targets.

### 1.2. Movement Command System
Once units are selected, the player can issue movement orders.

#### Command Execution:
*   **Activation:** When the **Left Mouse Button (LMB)** is pressed, the script casts a `Raycast` from the camera to the click point.
*   **Point Detection:** If the ray hits the ground surface, the world coordinates of that point are recorded.
*   **Target Update:** All units in the `selectedUnits` list are commanded to move to this destination.

#### Movement Implementation (NavMesh):
*   Each unit is equipped with a `NavMeshAgent` component.
*   Upon receiving a command from `SelectController`, the agent's `destination` property is updated.
*   **Optimization:** To prevent units from overlapping perfectly in one spot, the system relies on NavMesh obstacle avoidance and distance checks.

---

## Section 2: Unit System (Система спавна и юнитов)

This section describes the mechanism of unit spawning and the technical requirements for unit prefabs.

### 2.1. Spawning Logic (AutoCarCreate)
To automate army creation, the `AutoCarCreate` script is used. Instead of manual placement, the script manages generation through spawn points.

#### Workflow:
*   **Spawn Points:** The script uses its own child objects as coordinates for unit appearance. This allows for easy army repositioning by simply moving empty objects in the Unity Editor.
*   **Prefab Linking:** Prefab references are assigned in the script inspector. The script iterates through all spawn points and instantiates the corresponding prefabs.
*   **Automation:** The process triggers on scene start, ensuring a stable initial game state.

### 2.2. Unit Anatomy (Unit Requirements)
To function correctly with the `SelectController` and navigate the world, every unit prefab must have a specific set of components.

#### Mandatory Components:
1.  **"Enemy" Tag:** Essential for the selection system to recognize the unit.
2.  **NavMeshAgent:** Handles pathfinding, obstacle avoidance, and physical movement on the baked NavMesh surface.
3.  **Health Scripts (HP):** Components responsible for storing current health and managing the HP bar (which is activated upon selection).
4.  **Visual Indicators:** Selection marker objects that are disabled by default and activated by the `SelectController`.

#### NavMesh Configuration:
For units to function, the entire walkable game surface must be marked as **Static**, and the NavMesh must be baked in the Navigation window. Without this, `NavMeshAgent` components will fail to find paths.

---

## Section 3: Camera System (Система камеры)

This section describes the implementation of the camera control, which allows the player to survey the battlefield in a strategic mode.

### 3.1. Movement Mechanics
The camera moves in the XZ plane, mimicking classic RTS-style controls.

#### Control Logic:
*   **Movement (WASD):** The `W`, `A`, `S`, `D` keys shift the camera position along the X and Z axes.
*   **Acceleration (Shift):** While holding the `Shift` key, the camera movement speed **increases by 2x**, allowing for rapid traversal across the map.
*   **Rotation (Q/E):** The `Q` and `E` keys handle rotating the camera around the Y-axis (yaw).
*   **Zoom (Mouse Wheel):** The mouse wheel adjusts the distance to the target or the camera's tilt angle.

### 3.2. Technical Implementation
*   **Update Loop:** All movement and rotation calculations occur within the `Update` method to ensure immediate responsiveness to user input.
*   **Smoothing:** Linear interpolation (`Lerp`) or `SmoothDamp` is utilized to ensure fluid camera movement.
*   **Clamping:** Constraints are implemented for height and tilt angles to prevent the camera from clipping through the ground or flipping upside down.

---

## Section 4: Project Configuration (Настройки проекта)

This section describes the global Unity settings required for the project to function correctly.

### 4.1. Tags and Layers
The control and filtering systems rely on strict tag naming.

*   **"Enemy" Tag:** 
    *   **Purpose:** Used by `SelectController` to identify units that can be selected.
    *   **Important:** Any new unit type must be assigned this tag in the Inspector, or it will be ignored by the selection system.

### 4.2. Navigation and NavMesh
Unit movement is implemented via the NavMesh system.

*   **Static Objects:** All environment objects (ground, obstacles, walls) must be marked as **Static**.
*   **Baking:** After any change to level geometry, you must re-bake the NavMesh via `Window -> AI -> Navigation`.
*   **Troubleshooting:** If units do not move, verify that the surface is baked (blue area in the Navigation window).

### 4.3. Git and LFS Specifics
The project uses Git LFS for large assets (models, textures).

*   **.gitattributes File:** This file is critical. It defines which extensions are tracked by LFS. Do not delete or modify it without caution.
*   **Updating Assets:** Always run `git lfs pull` after pulling changes from the repository to replace pointers with actual asset files.
