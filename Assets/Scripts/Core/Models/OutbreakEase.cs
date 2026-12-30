using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Utility / Game Feel Helper]
    /// Kurva easing deterministik tanpa dependensi eksternal (mengikuti pedoman Unity craft-game-floors):
    /// dipakai untuk slide-in Persona Cut-In Banner (OutBack), ekspansi shockwave (OutCubic),
    /// dan pop-in angka damage kritis.
    /// </summary>
    public static class OutbreakEase
    {
        public static float OutCubic(float t)
        {
            t = Mathf.Clamp01(t);
            float inv = 1f - t;
            return 1f - inv * inv * inv;
        }

        public static float OutBack(float t, float overshoot = 1.70158f)
        {
            t = Mathf.Clamp01(t);
            float c3 = overshoot + 1f;
            float u = t - 1f;
            return 1f + c3 * u * u * u + overshoot * u * u;
        }

        public static float InOutQuad(float t)
        {
            t = Mathf.Clamp01(t);
            return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
        }
    }
}
