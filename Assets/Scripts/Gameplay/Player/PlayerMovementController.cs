using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Materi Minggu 10 TP304]
    /// Khusus menangani pergerakan karakter player (WASD / Panah) secara 2.5D di jalan raya
    /// (kiri-kanan X dan atas-bawah antar jalur Y) serta menjaga arah hadap karakter.
    /// </summary>
    public sealed class PlayerMovementController
    {
        public const float BaseMoveSpeedX = 390f;
        public const float BaseMoveSpeedY = 260f;
        public const float MinStageX = 150f;
        public const float MaxStageX = 1770f;
        public const float MinWalkY = 695f;
        public const float MaxWalkY = 935f;

        /// <summary>
        /// Fungsi untuk menggerakkan player berdasarkan arah input (W/A/S/D) dan kecepatan Hero.
        /// Mengembalikan jarak piksel yang ditempuh pada frame ini (dipakai tutorial langkah gerak).
        /// </summary>
        public float MovePlayer(PlayerSurvivor player, Vector2 inputDirection, float deltaTime, bool isCurrentlyShooting)
        {
            if (player == null || player.IsDead) return 0f;
            if (Mathf.Abs(inputDirection.x) <= 0.01f && Mathf.Abs(inputDirection.y) <= 0.01f) return 0f;

            float oldX = player.X;
            float oldY = player.Y;
            float newX = Mathf.Clamp(oldX + inputDirection.x * BaseMoveSpeedX * player.MoveSpeedScale * deltaTime, MinStageX, MaxStageX);
            float newY = Mathf.Clamp(oldY + inputDirection.y * BaseMoveSpeedY * player.MoveSpeedScale * deltaTime, MinWalkY, MaxWalkY);

            if (!isCurrentlyShooting && Mathf.Abs(inputDirection.x) > 0.01f)
            {
                player.SetFacingRight(inputDirection.x > 0f);
            }

            player.SetPosition(newX, newY);
            return Vector2.Distance(new Vector2(oldX, oldY), new Vector2(newX, newY));
        }

        /// <summary>Mengarahkan hadap karakter menuju posisi kursor mouse saat menembak.</summary>
        public void FaceTowardMouseX(PlayerSurvivor player, float mouseStageX)
        {
            if (player == null || player.IsDead) return;
            if (Mathf.Abs(mouseStageX - player.X) > 20f)
            {
                player.SetFacingRight(mouseStageX >= player.X);
                player.SyncVisualPosition();
            }
        }
    }
}
