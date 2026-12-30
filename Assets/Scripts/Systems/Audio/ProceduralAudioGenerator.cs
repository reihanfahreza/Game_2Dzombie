using UnityEngine;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Single Responsibility — Materi Minggu 10 TP304]
    /// Pabrik pembuat klip audio sintetis (procedural fallback) jika file .wav/.ogg di folder Resources/Audio belum tersedia.
    /// </summary>
    public static class ProceduralAudioGenerator
    {
        /// <summary>Membuat suara tembakan sintetis.</summary>
        public static AudioClip CreateShootClip()
        {
            int sr = 22050;
            int len = sr / 8;
            float[] data = new float[len];
            System.Random rng = new System.Random(101);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Pow(1f - t, 2.4f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float punch = Mathf.Sin(2f * Mathf.PI * (160f - 110f * t) * ((float)i / sr));
                data[i] = (noise * 0.65f + punch * 0.35f) * env;
            }
            AudioClip c = AudioClip.Create("SFX_Shoot", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara tembakan rail-sniper sintetis bertenaga untuk PHANTOM (Hero LUNA).</summary>
        public static AudioClip CreateSniperClip()
        {
            int sr = 22050;
            int len = sr / 4;
            float[] data = new float[len];
            System.Random rng = new System.Random(505);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Pow(1f - t, 2.0f);
                float crack = (float)(rng.NextDouble() * 2.0 - 1.0) * Mathf.Pow(1f - t, 3.2f);
                float rail = Mathf.Sin(2f * Mathf.PI * (920f - 760f * t) * ((float)i / sr)) * 0.42f;
                float thump = Mathf.Sin(2f * Mathf.PI * (120f - 65f * t) * ((float)i / sr)) * 0.45f;
                data[i] = Mathf.Clamp((crack * 0.55f + rail + thump) * env, -1f, 1f);
            }
            AudioClip c = AudioClip.Create("SFX_PhantomSniper", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara semburan api sintetis untuk INFERNO Launcher (Hero NOVA).</summary>
        public static AudioClip CreateFlameClip()
        {
            int sr = 22050;
            int len = sr / 3;
            float[] data = new float[len];
            System.Random rng = new System.Random(606);
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Sin(Mathf.Min(1f, t * 5f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - t, 1.35f);
                float raw = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.72f + raw * 0.28f;
                float boom = Mathf.Sin(2f * Mathf.PI * (110f - 55f * t) * ((float)i / sr)) * 0.35f;
                data[i] = Mathf.Clamp((lp * 1.15f + boom) * env, -1f, 1f);
            }
            AudioClip c = AudioClip.Create("SFX_InfernoFlame", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara ayunan &amp; lemparan kapak bertenaga (whoosh berat) untuk CRIMSON AXE (Hero ALEKK).</summary>
        public static AudioClip CreateAxeSwingClip()
        {
            int sr = 22050;
            int len = sr / 5;
            float[] data = new float[len];
            System.Random rng = new System.Random(707);
            float lp = 0f;
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Sin(t * Mathf.PI) * Mathf.Pow(1f - t * 0.45f, 1.4f);
                float raw = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.78f + raw * 0.22f;
                float sweep = Mathf.Sin(2f * Mathf.PI * (240f - 145f * t) * ((float)i / sr)) * 0.48f;
                data[i] = Mathf.Clamp((lp * 1.1f + sweep) * env, -1f, 1f);
            }
            AudioClip c = AudioClip.Create("SFX_CrimsonAxe", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara tebasan pedang cyber cepat (shing!) untuk CYBER KATANA (Hero ERIKA).</summary>
        public static AudioClip CreateKatanaSlashClip()
        {
            int sr = 22050;
            int len = sr / 6;
            float[] data = new float[len];
            System.Random rng = new System.Random(808);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Pow(1f - t, 1.9f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.35f;
                float ring = Mathf.Sin(2f * Mathf.PI * (1450f - 620f * t) * ((float)i / sr)) * 0.36f
                           + Mathf.Sin(2f * Mathf.PI * (2280f - 950f * t) * ((float)i / sr)) * 0.24f;
                data[i] = Mathf.Clamp((noise + ring) * env, -1f, 1f);
            }
            AudioClip c = AudioClip.Create("SFX_CyberKatana", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara dramatis aktivasi Skill Ultimate [F] (chime naik + sub-bass boom).</summary>
        public static AudioClip CreateUltimateActivateClip()
        {
            int sr = 22050;
            int len = (int)(sr * 0.52f);
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float sec = (float)i / sr;
                float env = Mathf.Sin(Mathf.Min(1f, t * 7f) * Mathf.PI * 0.5f) * Mathf.Pow(1f - t, 1.25f);
                float rise = Mathf.Sin(2f * Mathf.PI * (340f + 560f * t) * sec) * 0.32f;
                float chord = Mathf.Sin(2f * Mathf.PI * 523.25f * sec) * 0.22f
                            + Mathf.Sin(2f * Mathf.PI * 783.99f * sec) * 0.18f;
                float sub = Mathf.Sin(2f * Mathf.PI * (98f - 45f * t) * sec) * Mathf.Pow(1f - t, 2.1f) * 0.48f;
                data[i] = Mathf.Clamp((rise + chord + sub) * env, -1f, 1f);
            }
            AudioClip c = AudioClip.Create("SFX_UltimateActivate", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara kematian zombie sintetis.</summary>
        public static AudioClip CreateZombieDeathClip()
        {
            int sr = 22050;
            int len = sr / 4;
            float[] data = new float[len];
            System.Random rng = new System.Random(202);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.5f);
                float growl = Mathf.Sin(2f * Mathf.PI * (95f - 40f * t) * ((float)i / sr));
                float grit = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.3f;
                data[i] = (growl * 0.7f + grit) * env * 0.8f;
            }
            AudioClip c = AudioClip.Create("SFX_ZombieDeath", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara player terkena serangan sintetis.</summary>
        public static AudioClip CreateHurtClip()
        {
            int sr = 22050;
            int len = sr / 6;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = 1f - t;
                data[i] = Mathf.Sin(2f * Mathf.PI * (140f - 70f * t) * ((float)i / sr)) * env;
            }
            AudioClip c = AudioClip.Create("SFX_Hurt", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara penyembuhan (heal) sintetis.</summary>
        public static AudioClip CreateHealClip()
        {
            int sr = 22050;
            int len = sr / 3;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float freq = t < 0.5f ? 523.25f : 659.25f;
                float env = 1f - t * 0.7f;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sr)) * env * 0.5f;
            }
            AudioClip c = AudioClip.Create("SFX_Heal", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat suara klik tombol UI sintetis.</summary>
        public static AudioClip CreateClickClip()
        {
            int sr = 22050;
            int len = sr / 25;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                data[i] = Mathf.Sin(2f * Mathf.PI * 800f * ((float)i / sr)) * (1f - t) * 0.5f;
            }
            AudioClip c = AudioClip.Create("SFX_Click", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Membuat musik latar (BGM) dark survival sintetis jika file BGM tidak ditemukan.</summary>
        public static AudioClip CreateDarkSurvivalBgmClip()
        {
            int sr = 22050;
            int len = sr * 8;
            float[] data = new float[len];
            float[] bassNotes = { 55f, 55f, 65.41f, 49f }; // A1, A1, C2, G1
            for (int i = 0; i < len; i++)
            {
                float time = (float)i / sr;
                int bar = ((int)(time / 2f)) % bassNotes.Length;
                float f = bassNotes[bar];
                float pulse = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 2f * time);
                float drone = Mathf.Sin(2f * Mathf.PI * f * time) * 0.4f
                            + Mathf.Sin(2f * Mathf.PI * (f * 1.5f) * time) * 0.2f;
                data[i] = drone * pulse;
            }
            AudioClip c = AudioClip.Create("BGM_Outbreak", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }
    }
}
