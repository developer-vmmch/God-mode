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
        Vehicle,
        CharacterWheel,
        Mehazode,
        Cutscene,
        Menu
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

        // ─── Input Context State ───────────────────────────────────────────
        public static InputContext CurrentContext { get; set; } = InputContext.Gameplay;
        public static bool IsInputLocked => CurrentContext == InputContext.Cutscene || CurrentContext == InputContext.Menu;

        // ─── Movement Input (Normalized, Normalized Diagonals) ─────────────
        public static Vector2 MoveInput
        {
            get
            {
                if (IsInputLocked || CurrentContext == InputContext.CharacterWheel)
                    return Vector2.zero;

                Vector2 input = Vector2.zero;

                // Keyboard
                if (K != null)
                {
                    if (K.wKey.isPressed) input.y += 1f;
                    if (K.sKey.isPressed) input.y -= 1f;
                    if (K.dKey.isPressed) input.x += 1f;
                    if (K.aKey.isPressed) input.x -= 1f;
                }

                // Gamepad Left Stick
                if (G != null && input.sqrMagnitude < 0.01f)
                {
                    Vector2 stick = G.leftStick.ReadValue();
                    if (stick.magnitude > 0.15f) // Deadzone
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
            if (IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && K.leftShiftKey.isPressed) || (G != null && G.leftStickButton.isPressed);
        }

        public static bool WasJumpTriggered()
        {
            if (IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && K.spaceKey.wasPressedThisFrame) || (G != null && G.buttonSouth.wasPressedThisFrame);
        }

        public static bool WasCrouchTriggered()
        {
            if (IsInputLocked || CurrentContext == InputContext.CharacterWheel) return false;
            return (K != null && (K.leftCtrlKey.wasPressedThisFrame || K.cKey.wasPressedThisFrame)) || (G != null && G.buttonEast.wasPressedThisFrame);
        }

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

        public static Vector2 LookDelta
        {
            get
            {
                if (IsInputLocked || CurrentContext == InputContext.CharacterWheel)
                    return Vector2.zero;

                Vector2 delta = Vector2.zero;
                if (M != null)
                    delta += M.delta.ReadValue();

                if (G != null)
                {
                    Vector2 stick = G.rightStick.ReadValue();
                    if (stick.magnitude > 0.15f)
                        delta += stick * 120f * Time.deltaTime;
                }
                return delta;
            }
        }

        public static Vector2 MouseDelta => LookDelta;
        public static float ScrollDelta => (M != null && !IsInputLocked && CurrentContext != InputContext.CharacterWheel) ? M.scroll.ReadValue().y : 0f;

        // ─── UI & Menus ───────────────────────────────────────────────────
        public static bool WasMapToggleTriggered => (K != null && K.mKey.wasPressedThisFrame) || (G != null && G.selectButton.wasPressedThisFrame);
        public static bool WasMapToggleTriggeredMethod() => WasMapToggleTriggered;
        public static bool WasPauseTriggered => (K != null && K.escapeKey.wasPressedThisFrame) || (G != null && G.startButton.wasPressedThisFrame);
        public static bool WasResetTriggered => K != null && K.rKey.wasPressedThisFrame;
    }
}
