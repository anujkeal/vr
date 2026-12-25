# NovaSpace Phase 1 — Test & Verification Checklist

## 1. Unity Editor & Scene Setup
- [ ] Open `vr/` in Unity 2022.3 LTS+ with URP & AR Foundation packages resolved.
- [ ] Verify zero compile errors in Console across `NovaSpace.Core`, `NovaSpace.XR`, `NovaSpace.Environments`, `NovaSpace.UI`, and `NovaSpace.Editor`.
- [ ] Run **`NovaSpace > Build Main Scene`** and confirm `Assets/NovaSpace/Scenes/NovaSpaceMain.unity` opens with no missing script references.

## 2. Onboarding & Safety Warning
- [ ] Press Play: verify `SafetyWarningModal` appears first and blocks Home Space until **I Understand** is clicked.
- [ ] Verify the 3-step `OnboardingModal` appears after acknowledging safety, displays the detected mode on step 2, and reveals the curved Home Space on completion.
- [ ] Stop and replay: verify safety & onboarding are skipped on subsequent launches (`SettingsStore`).

## 3. Auto-Detection & Spatial Modes
- [ ] **Editor Play Mode:** Confirm `FlatTouch3D` activates automatically; drag mouse to look around the curved app arc.
- [ ] **Android ARCore Device:** Confirm camera permission prompt appears and `ARCore` mode activates with live passthrough.
- [ ] **Non-ARCore Android Device (with Gyro):** Confirm `LiteAR` activates with gyroscope head tracking and camera passthrough.

## 4. Curved Home Screen, Environments & Recenter
- [ ] Confirm all 6 floating app icons (`Cinema`, `3D Gallery`, `Browser`, `Environments`, `Control`, `Settings`) render in a curved arc and elevate/highlight on pointer hover.
- [ ] Rotate view away from center, click **Recenter**, and verify the Home Space smoothly aligns in front of the current gaze direction.
- [ ] Click **Environment** to cycle through `Mountain`, `Space`, `Studio`, and `Passthrough` (when supported) with steady 60 FPS frame times.
