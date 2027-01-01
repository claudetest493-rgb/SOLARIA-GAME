# SOLARIA Development Notes

## Opening valley update

- Corrected the hero's initial CharacterController height so the character starts on the meadow instead of floating above it.
- Corrected the Valley Keeper checkpoint so fall recovery returns the hero to ground level.
- Added a responsive title screen with the story premise and platform-specific control hints.
- Added a compass-style left/right/ahead guide and distance readout when all five Sun Crystals are collected.
- Restoring the Sun Shrine now changes the valley's ambient light and fog, and the restored state is applied when a completed save is loaded.
- Improved the Unity Actions workflow so a missing Unity license is detected before the Android runner performs disk cleanup.

Build outputs are not considered released until Unity produces and verifies the actual APK and Windows executable.