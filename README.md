# NovaSpace — Spatial Computing for Android

NovaSpace is an original AR/VR spatial computing frontend for Android 8.0+ built with Unity, C#, URP, AR Foundation, ARCore, Google Cardboard XR, and MediaPipe hand tracking, targeting 60 FPS across four auto-detected spatial modes:

1. **ARCore Mode** (6DoF AR passthrough)
2. **Lite AR Mode** (3DoF gyroscope + camera passthrough)
3. **Cardboard VR Mode** (stereoscopic side-by-side VR)
4. **Flat Touch 3D Mode** (touch/mouse 3D orbit fallback)

## Delivery Phases
- **Phase 1 (Implemented):** Project structure, device capability auto-detection & 4-mode rig router, onboarding & safety warnings, curved home screen of floating app icons, Mountain/Space/Studio/Passthrough environments, recenter HUD, and one-click Editor scene builder.
- **Phase 2 (Pending approval):** Movable & resizable frosted-glass windows, comfortable window placement solver, gaze-to-highlight + pinch-to-select + touch/dwell/controller fallbacks, Control Centre & Settings UI.
- **Phase 3 (Pending approval):** Virtual Cinema, 3D Gallery, and Spatial Browser.
- **Phase 4 (Pending approval):** Cardboard VR lens/IPD polish, MediaPipe hand tracking integration, and 60 FPS URP mobile optimization.

## Quick Start (Unity 2022.3 LTS+)
1. Open this repository in **Unity 2022.3.40f1** (or compatible 2022.3 LTS / Unity 6).
2. Switch Build Target to **Android** (Minimum API Level **26 / Android 8.0**).
3. Run menu **`NovaSpace > Build Main Scene`** to generate `Assets/NovaSpace/Scenes/NovaSpaceMain.unity`.
4. Press **Play** in the Editor (uses `FlatTouch3D` mode) or build to an Android device.
