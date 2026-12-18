# Zero To Billionaire — Unity Android prototype

Unity 2022.3.20f1 source project. This is an early playable prototype foundation, not a finished commercial game.

## Included
- Procedurally generated 3D shop scene
- Third-person movement and mobile virtual joystick
- Cash, stock, customer sales, hiring, shop upgrades and day cycle
- JSON save system
- Android ARM64 / IL2CPP configuration helpers
- Cloud-build preprocessor that generates the first scene if it is missing

## Build
Unity Cloud Build target: Android, branch `main`, project root (leave subfolder blank), Unity 2022.3.20f1. The build preprocessor creates `Assets/Scenes/BusinessDistrict.unity` and includes it in Build Settings.

## Important
This source has not yet been compiled or tested in Unity. Treat the first cloud build as a validation build. Check the build log and fix any compiler or Android toolchain errors before installing the APK. Cloud build usage may be metered; check the free allowance and cost controls before starting a build.
