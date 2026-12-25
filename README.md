# CLASSIC MOBILE

A Unity starter project for a realistic-style mobile Battle Royale prototype targeting iOS and Android.

## Current prototype foundation
- Third-person player movement using `CharacterController`
- Mobile on-screen movement and look input hooks
- Follow camera
- Basic match state and shrinking safe-zone logic
- Simple health component
- Unity project structure ready for assets and scenes

> This is a starter codebase, not a finished Battle Royale game. It does not yet include online multiplayer, finished maps, weapon models, animations, anti-cheat, matchmaking, or store-ready builds.

## Recommended setup
- Unity 2022.3 LTS or a compatible newer LTS version
- 3D (URP) project template
- Android Build Support (SDK, NDK, OpenJDK)
- iOS Build Support (requires macOS + Xcode for final iOS build)
- Target display: 1920x1080 where supported; mobile devices may use other native resolutions.

## Add the scripts
1. Create a new Unity project using the 3D (URP) template.
2. Copy the `Assets/CLASSIC_MOBILE` folder into the project's `Assets` folder.
3. Create a scene named `MainMenu` and another named `BattleRoyale`.
4. Add the scripts to GameObjects as described in `Docs/SETUP.md`.
5. Test on device before enabling high graphics settings.

## GitHub
Create a repository named `CLASSIC-MOBILE`, upload this folder, and commit the first version.


## Game logo
The CLASSIC MOBILE logo is included at `Assets/CLASSIC_MOBILE/Art/Logo/CLASSIC_MOBILE_Logo.png` and imported as a Sprite. You can use it on the title screen, loading screen, or app branding.
