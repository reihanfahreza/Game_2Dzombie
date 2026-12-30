using System;
using UnityEngine;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Data Model Class — Materi Minggu 3 TP304]
    /// Menyimpan kumpulan frame sprite animasi untuk satu karakter (Hero maupun Zombie):
    /// diam (idle), jalan (walk), lari (run), menembak/menyerang, terluka (hurt), dan mati (death).
    /// </summary>
    [Serializable]
    public class CharacterSpriteSet
    {
        public Sprite[] idle;
        public Sprite[] walk;
        public Sprite[] run;
        public Sprite[] shootOrAttack;
        public Sprite[] hurt;
        public Sprite[] death;

        [Tooltip("Khusus Hero: titik moncong senjata tempat peluru keluar (piksel dari kiri-atas frame). (0,0) = default ALEKK.")]
        public Vector2 muzzle;

        /// <summary>Mengecek apakah sprite set ini sudah memiliki frame idle yang valid.</summary>
        public bool HasValidFrames => idle != null && idle.Length > 0;
    }
}
