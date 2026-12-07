# Space Invaders

A C# / XNA academic game inspired by the classic arcade shooter. The project separates gameplay entities and rules from reusable game infrastructure, including screen navigation, input, collisions, sound and animation.

## Features

- Player ships, enemy formations, bullets and barriers.
- Score and life tracking.
- Welcome, gameplay, pause, level transition and game-over screens.
- Menu, sound and display settings.

## Architecture

- **Game layer:** gameplay entities, screens, scoring and play management.
- **Infrastructure:** service interfaces for input, collision and sound; event-driven collision notifications; stack-based screen navigation; composable sprite animations.

The infrastructure includes course framework code with original copyright notices retained in the source files.

## Getting started

Open the included Visual Studio solution and restore its original XNA dependencies. This is a historical project from 2020; current build compatibility has not been verified.

## Status

Academic project, retained as a demonstration of object-oriented game development.
