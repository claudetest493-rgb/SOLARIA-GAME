# SOLARIA — Cartoon Offline Adventure

A stylized 3D, story-driven offline adventure for Android and Windows, built with Unity 6.

## Current development milestone

The repository now includes:
- Unity 6 project scaffold and package manifest.
- Runtime-generated opening valley with stylized trees, landmarks and a player character.
- Third-person movement and follow camera.
- Five collectible Sun Crystals with a sparkle pickup effect.
- A final Sun Shrine objective that unlocks after all crystals are collected.
- A persistent story-complete ending state.
- A custom colorful hero assembled from stylized 3D parts, with a procedural walk cycle.
- A detailed Valley Keeper character with a glowing staff.
- A winding stone trail, pond, wildflowers, meadow rocks, and emissive crystal lighting.
- Procedurally generated crystal and victory chime sound effects.
- Floating fireflies and a warm-lit shrine landmark.
- Offline crystal progress saved with PlayerPrefs.
- On-screen quest HUD and a Valley Keeper story encounter.
- Android landscape layout, on-screen movement joystick, and right-side touch-drag camera control.
- Windows keyboard movement and right-mouse camera look.
- Unity Editor menu commands for creating the opening scene and building Windows / Android.
- A GitHub Actions workflow template for licensed Unity CI builds.

The opening level is currently a **playable foundation with a first story objective and ending**, not the finished full game. Polished imported character/environment assets, authored animation, recorded sound design, additional regions and missions, and device performance profiling remain in development.

## Engine and language

- Unity 6 (project version currently pinned to 6000.0.35f1)
- C# for Unity gameplay and editor tooling
- 3D cartoon-style direction
- Offline-first local save
- 60 FPS target; actual performance depends on device and scene complexity

## Open the project

1. Clone this repository.
2. In Unity Hub, choose **Add > Add project from disk** and select the cloned folder.
3. Open it with Unity 6. Allow package import to finish.
4. The editor setup script creates and registers `Assets/Scenes/SolariaOpening.unity`.
5. Press Play. The opening valley is generated at runtime.

## Build

In the Unity Editor, use the **SOLARIA** menu:
- **1 - Create or Refresh Opening Scene**
- **2 - Build Windows 64-bit**
- **3 - Build Android APK**

Build outputs are written to `Builds/Windows` and `Builds/Android`.

The GitHub Actions workflow at `.github/workflows/unity-build.yml` is a manual CI template. It requires valid Unity licensing secrets (`UNITY_LICENSE`, and where applicable `UNITY_EMAIL` / `UNITY_PASSWORD`) configured in repository Actions secrets before a remote build can succeed.

## Controls

- Windows: WASD / arrow keys to move; hold the right mouse button and move the mouse to orbit the camera.
- Android landscape: drag the left joystick to move; drag on the right side of the screen to look around.

## Important release status

No APK or EXE is being represented as built or tested yet. Release files will only be marked ready after successful Unity builds and runtime checks on target devices.
