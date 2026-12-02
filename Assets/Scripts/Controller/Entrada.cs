using UnityEngine;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

// CONTROLADOR: lee teclado y ratón. Funciona con el Input clásico o con el Input System.
public static class Entrada
{
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
    public static Vector2 Mover()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return Vector2.zero;
        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
        float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
    }

    public static bool Saltar() { return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame; }
    public static bool Pausa() { return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame; }
    public static Vector2 Raton() { return Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue() * 0.05f; }
#else
    public static Vector2 Mover() { return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); }
    public static bool Saltar() { return Input.GetKeyDown(KeyCode.Space); }
    public static bool Pausa() { return Input.GetKeyDown(KeyCode.Escape); }
    public static Vector2 Raton() { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); }
#endif
}
