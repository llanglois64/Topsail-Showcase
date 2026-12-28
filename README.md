
# Topsail: Rum n' Gold

A 3D pirate roguelite currently in development using Unity and C#.

## Overview

Topsail combines real-time naval combat, ship boarding, open-world exploration, and roguelite progression within a dynamic ocean environment.


## Gameplay

<img src="Screenshot1.png" width="100%">

<p align="center">
  <img src="Screenshot2.png" width="49%">
  <img src="Screenshot3.png" width="49%">
</p>


## Technical Highlights

### Ocean & Ship Simulation
Custom wave simulation, Rigidbody-based buoyancy, ship movement, and water shaders.

### Enemy AI
Weighted decision-making, directional weapon selection, autonomous navigation, and collision avoidance between ships.

### World Streaming
Cell-based entity spawning and despawning to manage an expansive ocean environment efficiently.

### Dynamic Difficulty
A combat director that scales enemy encounters over time, controlling enemy composition and spawn frequency.

### Modular Upgrade System
Data-driven upgrade architecture using ScriptableObjects, supporting stackable modifiers and unique weapon behaviours.

## Technologies

- C#
- Unity
- HLSL
- Universal Render Pipeline (URP)
- Git


## Code Samples

Selected adaptations of production systems, simplified for
readability and to remove game-specific dependencies.

| System | Technical Focus |
|---|---|
| [Ocean Simulation](CodeSamples/OceanSimulation.cs) | Wave superposition, phase continuity, surface normals |
| [Ship Physics](CodeSamples/ShipPhysics.cs) | Multi-point buoyancy, directional drag, steering |
| [Combat Director](CodeSamples/CombatDirector.cs) | Weighted sampling, exponential costs, spatial distribution |

These illustrative samples have not been independently
runtime-tested. The complete production source remains private.


## Development

**Developer:** Leo Langlois

**Role:** Independent Developer

**Status:** In development
