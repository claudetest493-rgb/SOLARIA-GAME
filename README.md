# SOLARIA — Cartoon Offline Adventure

A stylized 3D, story-driven offline adventure for Android and Windows, built with Unity 6.

## Current game features

- Runtime-generated opening valley with cartoon trees, landmarks, a pond, flowers, rocks, and a winding trail.
- Third-person player with a custom-built cartoon character, facial details, procedural walk cycle, jump, and sprint.
- Follow camera with touch-drag look on Android and right-mouse look on Windows.
- Five individually saved Sun Crystals with floating animation, sparkle bursts, and original generated chime sounds.
- Interactive Valley Keeper with three dialogue pages, gentle idle animation, and a safe checkpoint.
- Three optional ancient lore stones with readable inscriptions and saved discovery progress.
- Saved sound-effects mute setting in the pause menu.
- Respawn now clears stale movement input and falling velocity; the Valley Keeper checkpoint is saved locally and restored after restarting the game.
- Sun Shrine finale with an animated beacon, directional quest guidance, a restored-color lighting transition, and a persistent story-complete state.
- Progress migration for older saves and protection against collecting the same crystal twice.
- Pause/resume menu, mobile pause button, and recovery if the player falls below the level.
- Android landscape controls, pause/resume menu, on-screen control hints, and a 60 FPS target (actual performance depends on the device).

## Engine

- Unity 6 — project version 6000.0.35f1
- C# gameplay and editor tooling
- Offline-first local progress using PlayerPrefs
- Built-in Unity UI; no external art packages are required for the current runtime-generated level

## Open the project

1. Clone this repository.
2. In Unity Hub, choose Add > Add project from disk and select the cloned folder.
3. Open it with Unity 6000.0.35f1 or a compatible Unity 6 editor.
4. Allow Package Manager to finish resolving packages.
5. The editor setup script creates and registers Assets/Scenes/SolariaOpening.unity.
6. Press Play.

## Build locally

Use the SOLARIA menu in the Unity Editor:

- 1 - Create or Refresh Opening Scene
- 2 - Build Windows 64-bit
- 3 - Build Android APK

Local outputs:
- Windows: Builds/Windows/SOLARIA.exe
- Android: Builds/Android/SOLARIA.apk

Android requires the Android Build Support module in the Unity installation.

## GitHub Actions builds

The workflow .github/workflows/unity-build.yml supports manual builds for Android, Windows, or both. It also attempts builds when project files are pushed to main.

Before a remote build can run, configure a valid Unity Personal license file as the repository Actions secret UNITY_LICENSE. If required by the license setup, also configure UNITY_EMAIL and UNITY_PASSWORD. Never put license credentials in source files or chat messages.

Successful outputs are uploaded as separate workflow artifacts:
- SOLARIA-Android-APK
- SOLARIA-Windows-EXE

## Release status

This repository contains a playable opening-level foundation and a first story objective. It is not yet a fully content-complete commercial game. APK and EXE files must only be called final after successful Unity builds and runtime checks on the target devices. No unverified or placeholder binaries are included.