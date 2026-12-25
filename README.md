# Unity 6 Quick Scene & Build Validator v1.1 (Free Editor Tool)

A lightweight, zero-dependency **Unity 6 & Unity 2022.3+** Editor window that catches common pre-build mistakes in one click — including full **Unity 6 Build Profile (`BuildProfile.GetActiveBuildProfile()`)** scene-list support.

## What It Checks (v1.1.0)
- **Unity 6 Build Profiles & Global Build Settings:** Detects missing, deleted, or duplicate enabled scenes (and zero-scene builds).
- **Missing MonoBehaviour Scripts + 1-Click Select/Ping:** Recursively scans every loaded scene hierarchy and adds a **Select** button beside each broken GameObject to jump straight to it in the Hierarchy.
- **Read/Write Enabled Texture Spot-Check (New in v1.1):** Scans `Assets/` for textures with `Read/Write Enabled` (which silently doubles runtime RAM) with 1-click selection on the top offender.
- **Release Readiness Checks:** Warns if `Development Build` is left enabled or `PlayerSettings.bundleVersion` is blank.
- **1-Click Markdown Checklist:** Copies a clean pre-build validation summary straight to your clipboard for PRs or release notes.

## 10-Second Installation
1. Copy `QuickSceneValidatorWindow.cs` into any `Assets/Editor/` folder in your Unity project.
2. Open **Tools -> Meruto Labs -> Quick Scene & Build Validator (Free)**.
3. Click **Rescan** before every build (works across Built-in, URP, and HDRP with zero dependencies).

## Free Browser Calculators & Studio Hub
- **Meruto Labs Studio Hub (All 10 Free Tools):** https://meruto-labs.github.io/
- **Unity Texture & Audio VRAM Calculator:** https://merutolabs.itch.io/unity-texture-audio-vram-calculator-free-web-tool
- **Unity 6 Draw Call & Batching Budget Calculator:** https://merutolabs.itch.io/unity-draw-call-batching-budget-calculator-free-web-tool
- **VFXForge — Flipbook & Luma-Alpha Sprite Sheet Builder:** https://merutolabs.itch.io/vfxforge-unity-flipbook-luma-alpha-sprite-sheet-builder-free-web-tool

## Full Pro Unity 6 Editor Suite (Winter Sale 2026 — Through Jan 5)
Need deep **Texture/Audio RAM audits with 1-click batch fixes**, **Unused Asset & Build Size Cleaning**, **Reverse Dependency Graphs**, **PlayMode Changes Saving**, **Save Data Inspection**, or **CCTV Horror Security Systems**?

> Winter Sale (ends Jan 5, 2027): 40% OFF via code WINTER40 — links below auto-apply the discount.

- **Winter Sale 2026 Mega Bundle (All 8 Unity 6 Packages — Save 74% / $29):** https://itch.io/s/237606/unity-6-dev-horrorkit-winter-mega-bundle-all-8-packages
- **Unity 6 Complete 6-Tool Studio Suite on Gumroad (Use code `WINTER40` for 40% OFF):** https://mertskz.gumroad.com/l/pixbm/WINTER40
- **HorrorKit — CCTV Security Monitor & Anomaly System (Use code `WINTER40` for 40% OFF):** https://mertskz.gumroad.com/l/iqnqo/WINTER40

## License
MIT License — Copyright (c) 2026 Meruto Labs
