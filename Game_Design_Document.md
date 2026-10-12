# Game Design Document: Strategy Game

This document describes the vision, rules, and mechanics of the game.

---

## Section 1: High Concept (Концепция игры)

### 1.1. General Vision
**Strategy Game** is a minimalist tactical combat simulator. The game focuses on pure gameplay: managing a group of mobile units (vehicles) within a confined space.

*   **Setting:** The action takes place in an "Abstract Forest." This is a space with dense vegetation, clearings, and natural obstacles that affect unit movement. The absence of a narrative shifts the player's entire focus onto tactics and combat mechanics.
*   **Genre:** Micro-RTS (Real-Time Strategy).
*   **Atmosphere:** Tense, fast-paced skirmishes. A feeling of "hunting" in the forest, where choosing the right position for an attack is critical.

### 1.2. Core Goal
The primary objective of the player is the complete destruction of enemy units on the map.
*   **Victory Condition:** All objects with the `Enemy` tag are destroyed.
*   **Defeat Condition:** All of the player's own units are destroyed.

### 1.3. The Hook
The main feature of the game is **"Scalable Control."**
The player can instantly switch between micro-managing a single unit and macro-managing an entire army using the selection box system.

#### Developmental Ideas:
1.  **Forest Tactics:** Using trees as natural barriers. Vehicles may struggle in dense forest areas, forcing the player to find clearings (effective use of NavMesh).
2.  **The "Pack" Effect:** The more vehicles simultaneously attack a single target, the faster it is destroyed. This encourages the player to use the selection box for massive coordinated strikes.

---

## Section 2: Gameplay (Игровой процесс)

This section describes the internal logic of the game, the main player actions, and the rules of unit interaction.

### 2.1. Core Loop
The gameplay consists of a repeating cycle of actions leading the player to victory:
1. **Reconnaissance:** The player moves the camera through the forest to locate enemy unit clusters.
2. **Target Selection:** Using the selection box (RMB), the player selects a group of their own units.
3. **Tactical Maneuver:** The player issues a move command (LMB), attempting to flank the enemy or concentrate forces in one area.
4. **Combat & Attrition:** Units engage in combat. The player monitors HP bars and adjusts movement to replace damaged units with fresh ones.
5. **Clearance:** Repeating the cycle until all enemy units on the map are destroyed.

### 2.2. Control Experience
The controls are designed to make the player feel like a "commander from above."
*   **Sense of Scale:** The ability to switch between a single unit and an entire army creates a dynamic between micro-management and macro-management.
*   **Intuitiveness:** The use of standard RTS keys (WASD, LMB/RMB) allows the player to start playing without a long tutorial.

### 2.3. Combat System
Since this is a vehicle combat simulator, combat is based on the following rules:

*   **Automatic Attack:** Units automatically attack the nearest enemy when they enter range. The player does not need to issue an "attack" command; simply bringing units into contact with the enemy is sufficient.
*   **Clashes & Confrontation:** Combat is a "scuffle" between vehicles. Units deal damage to each other until one reaches 0 HP.
*   **Focus Fire Effect:** If multiple units attack a single target, the destruction speed increases proportionally to the number of attackers. This makes the "concentrated strike" tactic the most effective.

---

## Section 3: Units & Balance (Юниты и Баланс)

This section describes the characteristics of the single unit type used in the game.

### 3.1. Unit Description
The game features one base unit type: the **"Modified Vehicle."** This is a civilian car repurposed for military use (equipped with attack and defense hardware).

This approach creates a homogeneous army where tactical advantage is achieved not through different unit types, but through numbers, positioning, and force concentration.

### 3.2. Base Statistics (Stats)
Since all units are identical, balance is built on fixed parameters:

1.  **HP (Health Points):** The total durability of the vehicle. Determines how many hits a unit can take before destruction.
2.  **Speed:** The standard movement speed via `NavMeshAgent`. Identical for all vehicles.
3.  **Damage:** The amount of damage dealt to an enemy per attack/tick.
4.  **Attack Range:** The distance at which a vehicle automatically enters combat.

### 3.3. Balancing Principles & Tactics
With only one unit type, the primary tactical element becomes the **"Concentration Effect."**

*   **Numerical Advantage:** Since all unit stats are equal, the winner is whoever can gather more units in one spot and attack a single enemy simultaneously.
*   **"Wall" Tactic:** The player can use a group of vehicles as a living shield to protect damaged units while they retreat or regroup.
*   **Equal Odds:** Combat becomes a mathematical challenge: whoever concentrates the maximum damage on a target first wins.

---

## Section 4: Progression & Levels (Прогрессия и Уровни)

This section describes the structure of the levels and how the game can evolve over time.

### 4.1. Base Level Structure
At the current stage, the game consists of a single primary scene (`simplescene`).

*   **Map Design:** The map is a forest environment with natural obstacles.
*   **Force Deployment:** Units are deployed using the `AutoCarCreate` system, allowing for the quick creation of different combat scenarios (e.g., "encirclement" or "frontal assault").
*   **Mission Goal:** Complete clearance of the map from hostile units.

### 4.2. Development Roadmap
To evolve the project from a single scene into a full game, the following directions are proposed:

1.  **Mission Chain:** Creating a series of levels with increasing difficulty (from simple skirmishes to large-scale battles).
2.  **Environmental Variety:** Introducing new terrain types (swamps, mountains, abandoned cities) that affect vehicle movement speeds.
3.  **Upgrade System:** Implementing inter-level upgrades for the base unit (e.g., increasing HP or adding armor).
4.  **Scenario-based Objectives:** Introducing alternative goals (e.g., "Protect the Object" or "Escort a vehicle to point X") instead of simple annihilation.
