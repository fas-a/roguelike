# DUNGEOON

A 2D Top-Down Dungeon Survival Roguelike Game developed using Unity and C#.

## Game Overview

Dungeoon is a 2D top-down dungeon survival roguelike where players explore a mysterious dungeon filled with hostile creatures, dangerous encounters, and hidden treasures.

Each expedition features procedurally generated dungeon layouts, creating a different exploration experience in every run. Players must navigate through various rooms, fight enemies, and survive increasingly challenging encounters while managing their resources.

The game features two primary survival resources:

- **Health:** Represents the player's physical condition. When health reaches zero, the run ends.
- **Sanity:** Represents the player's mental stability. As sanity decreases, visual disturbances gradually affect the player's vision. When sanity reaches a critical state, the player begins to suffer additional damage.

Players progress through different room types, including combat encounters, ambushes, treasure rooms, and boss encounters.

**Objective:** Explore the dungeon, survive its encounters, and defeat the final boss to complete the expedition.

**Win Condition:** Defeat the final boss.

**Lose Condition:** The player's health reaches zero.

## How to Run

You can run by clone this project or go to the itch io site

Clone Project:
1. Download or clone this repository.
2. Open the project using Unity Hub.
3. Select Unity Editor version `6000.0.75f1`.
4. Open the main game scene.
5. Press Play to run the game in the Unity Editor.

Itch io Site
1. Go to https://fas-a.itch.io/dungeoon
2. Download the game
3. Unzip the file download
4. Open the executetable file

## Technical Decisions

### 1. Procedural Dungeon Generation

The dungeon is generated using a room-based procedural generation approach. Each room is represented by a room prefab and configured through ScriptableObjects.

This approach separates room configuration from generation logic, making it easier to add new room types and adjust their properties without modifying the core generation system.

### 2. Room-Based Architecture

The game uses a base `Room` class to define shared room functionality. Specialized room types, such as combat and ambush rooms, extend the base class while maintaining their own behaviors.

This allows different room types to share common functionality without tightly coupling their implementations.

### 3. Resource Management System

Player resources are managed through a dedicated player statistics system.

Health and sanity are tracked independently, allowing each resource to trigger different gameplay consequences. This keeps resource management separate from UI presentation and other gameplay systems.

### 4. Enemy and Combat System

Enemy behavior is divided into smaller components responsible for specific functionalities, such as movement, aggression, and statistics.

This component-based approach improves modularity and makes individual enemy behaviors easier to maintain and extend.

### 5. Data-Driven Configuration

ScriptableObjects are used to configure reusable game data, such as room configurations and enemy settings.

This reduces hardcoded dependencies and allows gameplay parameters to be adjusted directly through the Unity Inspector.

## What I Would Do With More Time

If I had an additional 2–3 days, I would prioritize the following improvements:

- **Dungeon Generation:** Improve procedural generation to support more varied room connections and ensure all generated layouts are reachable.
- **Resource Management:** Introduce additional resource-related decisions and more meaningful interactions between health and sanity.
- **Enemy Variety:** Add more enemy behaviors and attack patterns to make combat encounters more diverse.
- **Boss Mechanics:** Expand boss encounters with multiple attack patterns and distinct phases.
- **Game Balancing:** Adjust enemy difficulty, resource consumption, and encounter progression based on playtesting.
- **Polish:** Improve visual feedback, sound effects, animations, and UI responsiveness.

## Known Issues

- Some gameplay balancing may require further adjustments.
- Procedural generation may produce room layouts that need additional validation.
- Some enemy behaviors and boss mechanics may still be limited.
- Additional playtesting is required to identify edge cases and improve the overall experience.

---

**Engine:** Unity 6 (6000.0.75f1)  
**Language:** C#  
**Platform:** Windows PC  
**Genre:** 2D Top-Down Dungeon Survival Roguelike