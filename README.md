# Keep The Power Up

A Unity strategy/management game where you connect power generators to houses using cables, balancing limited resources against citizen happiness.

## Overview

Manage an expanding power grid by drawing cable connections from generators to buildings. Each connection costs cables and has a distance-based price. Keep houses powered to maintain happiness — unpowered buildings drain it over time. Upgrade via card choices that expand capacity or cable limits.

## Tech Stack

- **Engine:** Unity 6 (6000.3.1f1)
- **Render Pipeline:** Universal Render Pipeline (URP)
- **Input:** Unity Input System

## Code Highlights

| Script | Responsibility |
|--------|----------------|
| `GameManager` | Core game loop, happiness/cable economy, pause, game over |
| `LineController` | Cable drawing via raycast, distance-based cost calculation |
| `Generator` / `House` | Power distribution and connection management |
| `CardManager` / `Card` | Upgrade card UI and selection flow |
| `SpawnManager` | Procedural building/generator spawning |
| `CameraController` | Camera movement and controls |

## Repository Note

This repo contains **source code only** for portfolio purposes. Art assets, audio, and third-party packages are not included.

## Author

Ogulcan Ismik
