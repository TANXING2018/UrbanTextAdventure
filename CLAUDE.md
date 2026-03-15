# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands
- **Run Python Console Demo:** `python demo/text_adventure_demo.py` (Runs a 10-round console simulation or until player death)
- **Run VS Code Task:** Press `Ctrl+Shift+P` -> **Tasks: Run Task** -> **Run Text Adventure Demo**

## Architecture & Structure
This repository contains a text-based adventure game prototype with two different implementations (Python console and Unity).

### Core Mechanics
The game revolves around:
- Player attributes (hp, stamina, cold resistance)
- Turn-based loops where hp/cold drain naturally
- Random events that may have options and temperature checks
- Win/loss conditions (survive 10 rounds vs running out of hp/freezing)

### Python Implementation (`demo/`)
- Contains a console-based prototype of the game logic.
- Serves as a quick way to test game flow, attribute balancing, and event structures before porting to the engine.

### Unity Implementation (`Assets/Scripts/`)
- `TextAdventure.cs`: Contains the core game loop, Player state, Event models, and basic event execution logic. It uses simple classes instead of ScriptableObjects for the prototype.
- `GameController.cs`: A `MonoBehaviour` with a `[RuntimeInitializeOnLoadMethod]` that automatically creates a minimal UI (Canvas, Title, Start Button, Log Panel) at runtime, allowing the game to be tested in any empty scene without manual setup. It handles routing logs from `TextAdventure` to the UI.
- The project uses `LegacyRuntime.ttf` for text rendering to maintain compatibility with Unity 2020+ defaults.

## Future Expansion Areas
- Moving event and stage data from hardcoded lists to JSON/YAML configurations
- Expanding attribute types and adding complex end-game logic
- Full integration of the prototype logic into the Unity project structure