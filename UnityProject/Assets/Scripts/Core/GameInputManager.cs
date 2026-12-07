// GameInputManager.cs — POWER UNKNOWN V0.4.0 (Phase 02)
// CSVS IT Tech — Centralized Responsive Input Architecture
// Supports Keyboard, Mouse, Gamepad, Context Switching & Character Wheel.

using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CSVS.GodMode.Core
{
    public enum InputContext
    {
        Gameplay,
        Combat,
        Aiming,
        Sitting,
        Vehicle,
        CharacterWheel,
        Mehazode,
        Cutscene,
        Menu,
        DeveloperLab
    }

    public static class GameInputManager
    {
        // ─── Key mappings ──────────────────────────────────────────────────
        public const Key KeySuperPunch       = Key.F;
        public const Key KeyVehicleInteract  = Key.G;
        public const Key KeyGravityTether    = Key.Q;
        public const Key KeyGrabInteract     = Key.E;
        public const Key KeyCameraToggle     = Key.V;
        public const Key KeyMapToggle        = Key.M;
        public const Key KeyTransform        = Key.T;
        public const Key KeyCharacterWheel   = Key.LeftAlt;

        private static Keyboard K => Keyboard.current;
        private static Mouse    M => Mouse.current;
        private static Gamepad  G => Gamepad.current;

        // ─── Input Context State & User Settings ───────────────────────────
        public static InputContext CurrentContext { get; set; } = InputContext.Gameplay;
        public static bool IsInputLocked => CurrentContext == InputContext.Cutscene || CurrentContext == InputContext.Menu;
        public static bool HasWindowFocus { get; private set; } = true;
        public static float MouseSensitivity { get; set; } = 1.0f;
        public static float GamepadSensitivity { get; set; } = 1.0f;
        public static bool InvertY { get; set; } = false;
        public static float GamepadDeadzone { get; set; } = 0.15f;
        public static string ActiveInputDeviceName => (G != null && G.wasUpdatedThisFrame && G.leftStick.ReadValue().sqrMagnitude > 0.04f) ? "Gamepad" : "KeyboardMouse";

        // Optional deterministic test override for PlayMode control regression tests
        private static bool _hasTestOverride = false;
        private static Vector2 _testMove = Vector2.zero;
        private static Vector2 _testLook = Vector2.zero;
        private static float _testScroll = 0f;
        private static bool _testSprint = false;
        private static bool _testJump = false;

        public static void SetWindowFocus(bool hasFocus)
        {
            HasWindowFocus = hasFocus;
        }

        public static void SetTestOverride(Vector2 move, Vector2 look, float scroll = 0f, bool sprint = false, bool jump = false)
        {
            _hasTestOverride = true;
            _testMove = move;
            _testLook = look;
            _testScroll = scroll;
            _testSprint = sprint;
            _testJump = jump;
        }

        public static void ClearTestOverride()
        {
            _hasTestOverride = false;
            _testMove = Vector2.zero;
            _testLook = Vector2.zero;
            _testScroll = 0f;
            _testSprint = false;
            _testJump = false;
        }

        // ─── Movement Input (Normalized, Normalized Diagonals) ─────────────
        public static Vector2 MoveInput
        {
            get
            {
                if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel)
                    return Vector2.zero;

                Vector2 input = _hasTestOverride ? _testMove : Vector2.zero;

                // Keyboard
                if (!_hasTestOverride && K != null)
                {
                    if (K.wKey.isPressed) input.y += 1f;
                    if (K.sKey.isPressed) input.y -= 1f;
                    if (K.dKey.isPressed) input.x += 1f;
                    if (K.aKey.isPressed) input.x -= 1f;
                }

                // Gamepad Left Stick
                if (!_hasTestOverride && G != null && input.sqrMagnitude < 0.01f)
                {
                    Vector2 stick = G.leftStick.ReadValue();
                    if (stick.magnitude > GamepadDeadzone)
                        input = stick;
                }

                // Diagonal normalization prevents diagonal speed exploit
                if (input.sqrMagnitude > 1f)
                    input.Normalize();

                return input;
            }
        }

        // ─── Locomotion Modifiers ──────────────────────────────────────────
        public static bool IsSprintHeld()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            if (_hasTestOverride) return _testSprint;
            return (K != null && K.leftShiftKey.isPressed) || (G != null && G.leftStickButton.isPressed);
        }

        public static bool WasJumpTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            if (_hasTestOverride) return _testJump;
            return (K != null && K.spaceKey.wasPressedThisFrame) || (G != null && G.buttonSouth.wasPressedThisFrame);
        }

        public static bool WasCrouchTriggered()
        {
            if (IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && (K.leftCtrlKey.wasPressedThisFrame || K.cKey.wasPressedThisFrame)) || (G != null && G.buttonEast.wasPressedThisFrame);
        }

        public static bool WasWalkToggleTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return K != null && K.capsLockKey.wasPressedThisFrame;
        }

        public static bool WasSitTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return K != null && K.zKey.wasPressedThisFrame;
        }

        public static bool WasProneTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return K != null && K.xKey.wasPressedThisFrame;
        }

        public static bool WasDodgeTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && K.bKey.wasPressedThisFrame) || (G != null && G.buttonEast.wasPressedThisFrame);
        }

        public static bool WasReloadTriggered()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && K.rKey.wasPressedThisFrame) || (G != null && G.buttonNorth.wasPressedThisFrame);
        }

        public static bool IsAimOrBlockHeld()
        {
            if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel || CurrentContext == InputContext.Sitting) return false;
            return (M != null && M.rightButton.isPressed) || (G != null && G.leftTrigger.isPressed);
        }

        public static bool IsWeaponWheelHeld => !IsInputLocked && K != null && K.tabKey.isPressed;
        public static bool WasHoverOrSirenTriggered => !IsInputLocked && K != null && K.hKey.wasPressedThisFrame;

        // Flight controller aliases
        public static bool IsSprintOrBoostPressed => IsSprintHeld();
        public static bool WasAscendTriggered => WasJumpTriggered();
        public static bool IsAscendPressed => !IsInputLocked && ((K != null && K.spaceKey.isPressed) || (G != null && G.buttonSouth.isPressed));
        public static bool IsDescendPressed => !IsInputLocked && ((K != null && (K.leftCtrlKey.isPressed || K.cKey.isPressed)) || (G != null && G.buttonEast.isPressed));

        // ─── Character Selection Wheel (Left Alt / D-Pad) ───────────────────
        public static bool IsCharacterWheelHeld => K != null && K.leftAltKey.isPressed;
        public static bool WasCharacterWheelOpened => K != null && K.leftAltKey.wasPressedThisFrame;
        public static bool WasCharacterWheelClosed => K != null && K.leftAltKey.wasReleasedThisFrame;

        // Direct character hotkeys (1, 2, 3)
        public static bool WasCharacterSlot1Triggered => (K != null && K.digit1Key.wasPressedThisFrame) || (G != null && G.dpad.left.wasPressedThisFrame);
        public static bool WasCharacterSlot2Triggered => (K != null && K.digit2Key.wasPressedThisFrame) || (G != null && G.dpad.up.wasPressedThisFrame);
        public static bool WasCharacterSlot3Triggered => (K != null && K.digit3Key.wasPressedThisFrame) || (G != null && G.dpad.right.wasPressedThisFrame);

        // Character wheel radial cursor vector
        public static Vector2 WheelSelectionVector
        {
            get
            {
                if (G != null && G.rightStick.ReadValue().magnitude > 0.2f)
                    return G.rightStick.ReadValue();

                if (M != null)
                {
                    Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
                    Vector2 mousePos = M.position.ReadValue();
                    Vector2 dir = mousePos - screenCenter;
                    if (dir.magnitude > 20f)
                        return dir.normalized;
                }
                return Vector2.zero;
            }
        }

        // ─── Actions & Powers ──────────────────────────────────────────────
        public static bool WasVehicleInteractTriggered => !IsInputLocked && ((K != null && K.gKey.wasPressedThisFrame) || (G != null && G.buttonNorth.wasPressedThisFrame));
        public static bool WasVehicleInteractTriggeredMethod() => WasVehicleInteractTriggered;

        public static bool WasSuperPunchTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((K != null && K.fKey.wasPressedThisFrame) || (G != null && G.buttonWest.wasPressedThisFrame));
        public static bool WasGravityTetherTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((K != null && K.qKey.wasPressedThisFrame) || (G != null && G.leftShoulder.wasPressedThisFrame));
        public static bool WasGravityTetherReleased => !IsInputLocked && ((K != null && K.qKey.wasReleasedThisFrame) || (G != null && G.leftShoulder.wasReleasedThisFrame));
        public static bool WasGrabInteractTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((K != null && K.eKey.wasPressedThisFrame) || (G != null && G.rightShoulder.wasPressedThisFrame));

        public static bool WasPrimaryFireTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((M != null && M.leftButton.wasPressedThisFrame) || (G != null && G.rightTrigger.wasPressedThisFrame));
        public static bool IsPrimaryFireHeld => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((M != null && M.leftButton.isPressed) || (G != null && G.rightTrigger.isPressed));
        public static bool WasSecondaryFireTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((M != null && M.rightButton.wasPressedThisFrame) || (G != null && G.leftTrigger.wasPressedThisFrame));

        // Method variants for compatibility
        public static bool WasSuperPunchTriggeredMethod() => WasSuperPunchTriggered;
        public static bool WasGravityTetherTriggeredMethod() => WasGravityTetherTriggered;
        public static bool WasGravityTetherReleasedMethod() => WasGravityTetherReleased;
        public static bool WasGrabInteractTriggeredMethod() => WasGrabInteractTriggered;
        public static bool WasPrimaryFireTriggeredMethod() => WasPrimaryFireTriggered;
        public static bool IsPrimaryFireHeldMethod() => IsPrimaryFireHeld;
        public static bool WasSecondaryFireTriggeredMethod() => WasSecondaryFireTriggered;

        // ─── Mode / Transformation: T key ─────────────────────────────────
        public static bool WasTransformTriggered => !IsInputLocked && CurrentContext != InputContext.CharacterWheel && ((K != null && K.tKey.wasPressedThisFrame) || (G != null && G.dpad.down.wasPressedThisFrame));
        public static bool WasTransformTriggeredMethod() => WasTransformTriggered;

        // ─── Camera Look ───────────────────────────────────────────────────
        public static bool WasCameraToggleTriggered => !IsInputLocked && ((K != null && K.vKey.wasPressedThisFrame) || (G != null && G.rightStickButton.wasPressedThisFrame));
        public static bool WasCameraToggleTriggeredMethod() => WasCameraToggleTriggered;

        /// <summary>
        /// Frame-rate-independent mouse pixel delta (NOT multiplied by Time.deltaTime).
        /// </summary>
        public static Vector2 MouseLookDelta
        {
            get
            {
                if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel)
                    return Vector2.zero;
                if (_hasTestOverride)
                    return _testLook;
                Vector2 raw = M != null ? M.delta.ReadValue() : Vector2.zero;
                raw *= MouseSensitivity;
                if (InvertY) raw.y = -raw.y;
                return raw;
            }
        }

        /// <summary>
        /// Continuous gamepad right-stick look velocity (caller multiplies by Time.deltaTime).
        /// </summary>
        public static Vector2 GamepadLookDelta
        {
            get
            {
                if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel || G == null)
                    return Vector2.zero;
                Vector2 stick = G.rightStick.ReadValue();
                if (stick.magnitude <= GamepadDeadzone) return Vector2.zero;
                Vector2 res = stick * (140f * GamepadSensitivity);
                if (InvertY) res.y = -res.y;
                return res;
            }
        }

        public static Vector2 LookDelta => MouseLookDelta + GamepadLookDelta * Time.deltaTime;
        public static Vector2 MouseDelta => MouseLookDelta;

        /// <summary>
        /// Device-normalized scroll wheel delta (Windows Mouse.scroll returns +/-120 per notch -> normalized to +/-1).
        /// </summary>
        public static float ScrollDelta
        {
            get
            {
                if (!HasWindowFocus || IsInputLocked || CurrentContext == InputContext.CharacterWheel)
                    return 0f;
                if (_hasTestOverride)
                    return Mathf.Clamp(_testScroll, -3f, 3f);
                if (M == null) return 0f;
                float raw = M.scroll.ReadValue().y;
                if (Mathf.Abs(raw) < 0.001f) return 0f;
                float normalized = Mathf.Abs(raw) > 5f ? raw / 120f : raw;
                return Mathf.Clamp(normalized, -3f, 3f);
            }
        }

        // ─── UI & Menus ───────────────────────────────────────────────────
        public static bool WasMapToggleTriggered => (K != null && K.mKey.wasPressedThisFrame) || (G != null && G.selectButton.wasPressedThisFrame);
        public static bool WasMapToggleTriggeredMethod() => WasMapToggleTriggered;
        public static bool WasPauseTriggered => (K != null && K.escapeKey.wasPressedThisFrame) || (G != null && G.startButton.wasPressedThisFrame);
        public static bool WasResetTriggered => K != null && K.rKey.wasPressedThisFrame;
    }
}
