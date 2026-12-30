using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Materi Minggu 10 TP304]
    /// Bertanggung jawab khusus membaca input dari pemain (Keyboard WASD/Panah, R, E/H, Q, Spasi, dan Mouse)
    /// agar kompatibel dengan Unity Input System baru maupun Legacy Input Manager.
    /// </summary>
    public sealed class PlayerInputReader
    {
        /// <summary>Membaca arah gerak 2.5D dari tombol W/A/S/D atau tombol Panah (sudah dinormalisasi).</summary>
        public Vector2 ReadMoveDirection()
        {
            float moveX = 0f;
            float moveY = 0f;
            if (GetKey(KeyCode.A) || GetKey(KeyCode.LeftArrow)) moveX -= 1f;
            if (GetKey(KeyCode.D) || GetKey(KeyCode.RightArrow)) moveX += 1f;
            if (GetKey(KeyCode.W) || GetKey(KeyCode.UpArrow)) moveY -= 1f;   // Atas di kanvas = Y mengecil
            if (GetKey(KeyCode.S) || GetKey(KeyCode.DownArrow)) moveY += 1f; // Bawah di kanvas = Y membesar

            Vector2 dir = new Vector2(moveX, moveY);
            if (dir.sqrMagnitude > 1f) dir.Normalize();
            return dir;
        }

        /// <summary>Mengecek apakah tombol gerak sedang ditekan.</summary>
        public bool IsAnyMoveKeyHeld()
        {
            return GetKey(KeyCode.A) || GetKey(KeyCode.D) || GetKey(KeyCode.W) || GetKey(KeyCode.S)
                || GetKey(KeyCode.LeftArrow) || GetKey(KeyCode.RightArrow) || GetKey(KeyCode.UpArrow) || GetKey(KeyCode.DownArrow);
        }

        /// <summary>Mengecek apakah tombol Reload (R) baru ditekan.</summary>
        public bool IsReloadPressed() => GetKeyDown(KeyCode.R);

        /// <summary>Mengecek apakah tombol Medkit / Heal (E atau H) baru ditekan.</summary>
        public bool IsHealPressed() => GetKeyDown(KeyCode.E) || GetKeyDown(KeyCode.H);

        /// <summary>Mengecek apakah tombol buka Kotak Peluru / Ammo Box (Q) baru ditekan.</summary>
        public bool IsAmmoBoxPressed() => GetKeyDown(KeyCode.Q);

        /// <summary>Mengecek apakah tombol Skill Ultimate Hero (F) baru ditekan.</summary>
        public bool IsUltimatePressed() => GetKeyDown(KeyCode.F);

        /// <summary>Mengecek apakah tombol tembak (Spasi) sedang ditahan.</summary>
        public bool IsSpaceFireHeld() => GetKey(KeyCode.Space);

        /// <summary>
        /// Mengecek apakah tombol kiri Mouse sedang ditekan di area arena tempur (bukan tombol Pause/Item HUD).
        /// Jika ya, mengembalikan koordinat X mouse di skala layar 1920px melalui parameter <paramref name="mouseStageX"/>.
        /// </summary>
        public bool IsMouseFireHeldOnStage(out float mouseStageX)
        {
            mouseStageX = 0f;
            if (!GetMouseLeftButton() || IsPointerOverInteractiveHud()) return false;
            mouseStageX = GetMouseStageX();
            return true;
        }

        /// <summary>Helper lintas Input System untuk mengecek tombol keyboard sedang ditahan.</summary>
        public static bool GetKey(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                switch (key)
                {
                    case KeyCode.A: if (Keyboard.current.aKey.isPressed) return true; break;
                    case KeyCode.D: if (Keyboard.current.dKey.isPressed) return true; break;
                    case KeyCode.W: if (Keyboard.current.wKey.isPressed) return true; break;
                    case KeyCode.S: if (Keyboard.current.sKey.isPressed) return true; break;
                    case KeyCode.LeftArrow: if (Keyboard.current.leftArrowKey.isPressed) return true; break;
                    case KeyCode.RightArrow: if (Keyboard.current.rightArrowKey.isPressed) return true; break;
                    case KeyCode.UpArrow: if (Keyboard.current.upArrowKey.isPressed) return true; break;
                    case KeyCode.DownArrow: if (Keyboard.current.downArrowKey.isPressed) return true; break;
                    case KeyCode.Space: if (Keyboard.current.spaceKey.isPressed) return true; break;
                    case KeyCode.R: if (Keyboard.current.rKey.isPressed) return true; break;
                    case KeyCode.H: if (Keyboard.current.hKey.isPressed) return true; break;
                    case KeyCode.E: if (Keyboard.current.eKey.isPressed) return true; break;
                }
            }
#endif
            try { return Input.GetKey(key); }
            catch { return false; }
        }

        /// <summary>Helper lintas Input System untuk mengecek tombol keyboard baru saja ditekan pada frame ini.</summary>
        public static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                switch (key)
                {
                    case KeyCode.A: if (Keyboard.current.aKey.wasPressedThisFrame) return true; break;
                    case KeyCode.D: if (Keyboard.current.dKey.wasPressedThisFrame) return true; break;
                    case KeyCode.W: if (Keyboard.current.wKey.wasPressedThisFrame) return true; break;
                    case KeyCode.S: if (Keyboard.current.sKey.wasPressedThisFrame) return true; break;
                    case KeyCode.LeftArrow: if (Keyboard.current.leftArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.RightArrow: if (Keyboard.current.rightArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.UpArrow: if (Keyboard.current.upArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.DownArrow: if (Keyboard.current.downArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.Space: if (Keyboard.current.spaceKey.wasPressedThisFrame) return true; break;
                    case KeyCode.R: if (Keyboard.current.rKey.wasPressedThisFrame) return true; break;
                    case KeyCode.H: if (Keyboard.current.hKey.wasPressedThisFrame) return true; break;
                    case KeyCode.E: if (Keyboard.current.eKey.wasPressedThisFrame) return true; break;
                    case KeyCode.Q: if (Keyboard.current.qKey.wasPressedThisFrame) return true; break;
                    case KeyCode.F: if (Keyboard.current.fKey.wasPressedThisFrame) return true; break;
                    case KeyCode.Escape: if (Keyboard.current.escapeKey.wasPressedThisFrame) return true; break;
                    case KeyCode.P: if (Keyboard.current.pKey.wasPressedThisFrame) return true; break;
                    case KeyCode.G: if (Keyboard.current.gKey.wasPressedThisFrame) return true; break;
                    case KeyCode.B: if (Keyboard.current.bKey.wasPressedThisFrame) return true; break;
                    case KeyCode.F1: if (Keyboard.current.f1Key.wasPressedThisFrame) return true; break;
                }
            }
#endif
            try { return Input.GetKeyDown(key); }
            catch { return false; }
        }

        private static bool GetMouseLeftButton()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null && Mouse.current.leftButton.isPressed) return true;
#endif
            try { return Input.GetMouseButton(0); }
            catch { return false; }
        }

        private static Vector2 GetMouseScreenPos()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null) return Mouse.current.position.ReadValue();
#endif
            try { return Input.mousePosition; }
            catch { return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); }
        }

        private static float GetMouseStageX()
        {
            Vector2 mp = GetMouseScreenPos();
            float normX = Mathf.Clamp01(mp.x / Mathf.Max(1f, Screen.width));
            return normX * 1920f;
        }

        private static bool IsPointerOverInteractiveHud()
        {
            Vector2 mp = GetMouseScreenPos();
            float mx = mp.x / Mathf.Max(1f, Screen.width) * 1920f;
            float my = (1f - mp.y / Mathf.Max(1f, Screen.height)) * 1080f;
            if (mx > 1700f && my < 180f) return true; // area tombol Pause/Mute kanan atas
            if (mx < 476f && my > 850f) return true;  // area tombol Medkit [E], Ammo Box [Q] & Ultimate [F] kiri bawah
            return false;
        }
    }
}
