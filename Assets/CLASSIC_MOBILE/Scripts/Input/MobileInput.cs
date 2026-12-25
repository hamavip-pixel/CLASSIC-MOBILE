using UnityEngine;

namespace ClassicMobile
{
    public static class MobileInput
    {
        public static Vector2 Move { get; private set; }
        public static Vector2 Look { get; private set; }
        public static bool JumpPressed { get; private set; }

        public static void SetMove(Vector2 value) => Move = Vector2.ClampMagnitude(value, 1f);
        public static void SetLook(Vector2 value) => Look = Vector2.ClampMagnitude(value, 1f);
        public static void PressJump() => JumpPressed = true;
        public static bool ConsumeJump()
        {
            bool value = JumpPressed;
            JumpPressed = false;
            return value;
        }
        public static void ResetLook() => Look = Vector2.zero;
    }
}
