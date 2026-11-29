# Rinne Terminal

An isometric action roguelite, built solo in Unity. This repository holds the first playable prototype of the core systems. All art is placeholder.

**Demo video:** https://drive.google.com/file/d/1rFrg1CA0oJEuxInDkDgXeSlPL1e-ALxu/view?usp=sharing
**Playable prototype:** [Play on itch.io](https://erenkowicz.itch.io/rinne-terminal-prototype)

## What's in the prototype

- **Player:** movement, dash and melee attack
- **Enemies:** each one waits in its own area, lunges at the player when the player enters, then returns to its spot
- **Room encounters:** a room manager tracks the enemies in a room, and the door opens once enough of them are defeated
- **Terminal interaction:** a timing minigame at a cube; stop the moving bar inside the green zone to open the door
- **Trigger doors:** a door that opens when the player enters an area
- **Camera:** a smoothed follow camera

## Tech

- Unity 6.3 LTS (6000.3.17f1)
- C#

## Run it

1. Clone the repository.
2. Open the project with Unity 6000.3 LTS.
3. Open the scene `Sahne` and press Play.

## Code structure

| Script | Role |
| --- | --- |
| `PlayerMovement` | Rigidbody-based movement with acceleration/deceleration, isometric input, mouse aiming |
| `DashAbility` | Dash with an invulnerability window, cooldown and a `CanDash` switch |
| `WhipAttack` | Melee attack: windup, active time, cooldown (coroutine) and an `OverlapBox` hitbox |
| `IDamageable` | Shared damage interface used by the whip, enemies and test targets |
| `KoseFaresi` | Ambush enemy with a state machine: Lurking → Telegraphing → Lunging → Returning |
| `RoomEncounter` | Tracks the enemies of a room and opens its doors when all are defeated |
| `DoorController` | One door component, opened by `RoomEncounter`, `TerminalHack` or `DoorTriggerZone` |
| `TerminalHack` | Timing minigame: stop the moving bar inside the green zone |
| `DoorTriggerZone` | Opens doors when the player enters an area |
| `CameraFollow` | Smoothed follow camera (`SmoothDamp`) |
| `FinalChoiceTest` | Prototype of a final choice scene, used in a separate test scene |

## Status and known issues

This is an early prototype, not a finished game.

- The terminal timing minigame is still buggy.
- Everything is placeholder: boxes for characters and walls, no final art or audio.

## Author

Eren Özdemir, Computer Programming student at Gazi University, Ankara.

- GitHub: [ErennOzdemir](https://github.com/ErennOzdemir)
- LinkedIn: [erenozdemirr](https://www.linkedin.com/in/erenozdemirr)
