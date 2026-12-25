# Scene setup

## 1. Player
- Create a Capsule named `Player`.
- Add `CharacterController`.
- Add `MobilePlayerController`.
- Create an empty child named `CameraTarget` at local position `(0, 1.5, 0)`.
- Assign `CameraTarget` to the controller's `cameraTarget` field.
- Add `PlayerHealth`.

## 2. Camera
- Add a Camera to the scene.
- Add `ThirdPersonCamera` to the Camera.
- Assign the Player transform and its CameraTarget.
- Set camera distance to about 4.5.

## 3. Mobile controls
Create a Canvas (Screen Space - Overlay), then add:
- A left-side movement joystick area (or four UI buttons).
- A right-side look drag area.
- A jump button.

For a first test without a joystick prefab, use keyboard WASD and mouse in the Unity Editor. On mobile, connect UI pointer events to `MobileInput.SetMove`, `MobileInput.SetLook`, and `MobileInput.PressJump`.

## 4. Match manager
Create an empty GameObject named `MatchManager`, attach `BattleRoyaleMatchManager`, and set a safe-zone centre and radius.

## 5. Safe zone
Create a Cylinder or transparent ring as a visual indicator. The manager currently provides radius/state logic only; connect its radius to your visual ring in a later iteration.
