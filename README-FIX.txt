CLASSIC MOBILE - Unity project structure fix

Copy the folders in this ZIP into the root of your CLASSIC-MOBILE repository,
keeping the same folder structure, and commit the files.

This fixes the missing Unity project metadata check. It does NOT create a
finished game, scenes, multiplayer, or guarantee a successful player build.
The next build may reveal additional Unity compilation or scene configuration
requirements.

Unity editor version: 6000.0.32f1

Required GitHub Actions secrets for GameCI:
- UNITY_LICENSE
- UNITY_EMAIL
- UNITY_PASSWORD

Never publish your Unity license or account credentials in the repository.
