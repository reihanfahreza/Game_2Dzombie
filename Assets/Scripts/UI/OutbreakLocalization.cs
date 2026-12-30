using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using Outbreak.Systems;

namespace Outbreak.UI
{
    /// <summary>Daftar bahasa yang didukung di dalam game OUTBREAK.</summary>
    public enum GameLanguage
    {
        English = 0,
        Indonesian = 1,
        Chinese = 2
    }

    /// <summary>
    /// [OOP: Single Responsibility — Mesin Lokalisasi Terpisah dari Data Kamus]
    /// Mengelola penerjemahan teks UI ke Bahasa Inggris, Indonesia, dan Mandarin (中文).
    /// Data kamus dipisah rapi ke <see cref="LocalizationDictionaryId"/> dan <see cref="LocalizationDictionaryZh"/>.
    /// </summary>
    public static class OutbreakLocalization
    {
        public static GameLanguage Current { get; private set; } = GameLanguage.English;

        private static Dictionary<string, string> _anyToEn;
        private static readonly Dictionary<int, float> ButtonLabelSizes = new Dictionary<int, float>();

        /// <summary>Mengubah bahasa aktif permainan.</summary>
        public static void SetLanguage(GameLanguage language)
        {
            Current = language;
        }

        /// <summary>Menerjemahkan satu teks bahasa Inggris ke bahasa yang sedang aktif.</summary>
        public static string Tr(string english)
        {
            if (Current == GameLanguage.English || string.IsNullOrEmpty(english)) return english;
            if (Current == GameLanguage.Chinese)
                return LocalizationDictionaryZh.Entries.TryGetValue(english, out string zh) ? zh : english;
            return LocalizationDictionaryId.Entries.TryGetValue(english, out string id) ? id : english;
        }

        /// <summary>Menerjemahkan format string dengan placeholder {0}, {1}, dst.</summary>
        public static string TrF(string englishFormat, params object[] args)
        {
            return string.Format(Tr(englishFormat), args);
        }

        /// <summary>
        /// Mengembalikan seluruh karakter unik Bahasa Mandarin agar Editor bisa membangun fallback TMP_FontAsset CJK.
        /// </summary>
        public static string GetAllChineseCharacters()
        {
            var seen = new HashSet<char>();
            var sb = new StringBuilder(1024);
            void Add(string s)
            {
                if (string.IsNullOrEmpty(s)) return;
                for (int i = 0; i < s.Length; i++)
                {
                    char c = s[i];
                    if (c >= 0x20 && seen.Add(c)) sb.Append(c);
                }
            }
            Add("中文简体繁體0123456789·•—–+-/%:!?()[]（）《》「」：、。，！？”“");
            foreach (var pair in LocalizationDictionaryZh.Entries) Add(pair.Value);
            return sb.ToString();
        }

        /// <summary>
        /// Menerapkan terjemahan bahasa aktif ke semua komponen TextMeshProUGUI di bawah root.
        /// </summary>
        public static void ApplyTo(Transform root)
        {
            if (root == null) return;
            if (_anyToEn == null) BuildReverseTable();

            foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                string text = tmp.text;
                if (string.IsNullOrEmpty(text)) continue;

                string english = _anyToEn.TryGetValue(text, out string original) ? original : text;
                string target = Tr(english);
                if (target != text) tmp.text = target;

                if (tmp.transform.parent != null && tmp.transform.parent.GetComponent<OutbreakButton>() != null)
                {
                    FitButtonLabel(tmp);
                }
            }
        }

        private static void FitButtonLabel(TextMeshProUGUI tmp)
        {
            int id = tmp.GetInstanceID();
            if (!ButtonLabelSizes.TryGetValue(id, out float size))
            {
                size = tmp.fontSize;
                ButtonLabelSizes[id] = size;
            }
            tmp.enableAutoSizing = true;
            tmp.fontSizeMax = size;
            tmp.fontSizeMin = size * 0.55f;
            tmp.margin = new Vector4(10f, 0f, 10f, 0f);
        }

        private static void BuildReverseTable()
        {
            _anyToEn = new Dictionary<string, string>();
            foreach (var pair in LocalizationDictionaryId.Entries)
            {
                if (pair.Value == pair.Key) continue;
                if (!_anyToEn.ContainsKey(pair.Value) && !LocalizationDictionaryId.Entries.ContainsKey(pair.Value))
                    _anyToEn[pair.Value] = pair.Key;
            }
            foreach (var pair in LocalizationDictionaryZh.Entries)
            {
                if (pair.Value == pair.Key) continue;
                if (!_anyToEn.ContainsKey(pair.Value) && !LocalizationDictionaryZh.Entries.ContainsKey(pair.Value))
                    _anyToEn[pair.Value] = pair.Key;
            }
        }
    }
}
