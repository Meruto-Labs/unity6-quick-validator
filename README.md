# Unity 6 Quick Scene & Build Validator (Free Editor Tool)

A lightweight, zero-dependency **Unity 6 & Unity 2022.3+** Editor window that catches common pre-build mistakes in one click — including full **Unity 6 Build Profile (`BuildProfile.GetActiveBuildProfile()`)** scene-list support.

## What It Checks
- **Unity 6 Build Profiles & Global Build Settings:** Detects missing, deleted, or duplicate enabled scenes (and zero-scene builds).
- **Missing MonoBehaviour Scripts:** Recursively scans every loaded scene hierarchy for broken/missing script references.
- **Release Readiness Checks:** Warns if `Development Build` is left enabled or `PlayerSettings.bundleVersion` is blank.
- **1-Click Markdown Checklist:** Copies a clean pre-build validation summary straight to your clipboard for PRs or release notes.

## 10-Second Installation
1. Copy `QuickSceneValidatorWindow.cs` into any `Assets/Editor/` folder in your Unity project.
2. Open **Tools -> Meruto Labs -> Quick Scene & Build Validator (Free)**.
3. Click **Rescan** before every build (works across Built-in, URP, and HDRP with zero dependencies).

## Free Browser Calculators for Unity Developers
- **Unity Texture & Audio VRAM Calculator:** https://merutolabs.itch.io/unity-texture-audio-vram-calculator-free-web-tool
- **Unity 6 Draw Call & Batching Budget Calculator:** https://merutolabs.itch.io/unity-draw-call-batching-budget-calculator-free-web-tool
- **VFXForge — Flipbook & Luma-Alpha Sprite Sheet Builder:** https://merutolabs.itch.io/vfxforge-unity-flipbook-luma-alpha-sprite-sheet-builder-free-web-tool

## Full Pro Unity 6 Editor Suite (Meruto Labs)
Need deep **Texture/Audio RAM audits with 1-click batch fixes**, **Unused Asset & Build Size Cleaning**, **Reverse Dependency Graphs**, **PlayMode Changes Saving**, **Save Data Inspection**, or **CCTV Horror Security Systems**?

- **Winter Sale 2026 Mega Bundle (All 8 Unity 6 Packages — Save 74% / $29):** https://itch.io/s/237606/unity-6-dev-horrorkit-winter-mega-bundle-all-8-packages
- **Unity 6 Complete 6-Tool Studio Suite ($34 on Gumroad — Save 60%):** https://mertskz.gumroad.com/l/pixbm
- **HorrorKit — CCTV Security Monitor & Anomaly System ($19):** https://mertskz.gumroad.com/l/iqnqo

## License
MIT License — Copyright (c) 2026 Meruto Labs
