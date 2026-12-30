using System;
using System.Collections.Generic;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass EventMinigameBase #2]
    /// Minigame 2: SIGNAL DECRYPT — Puzzle Word Radar 9x9 bertema OUTBREAK (Hero, Zombie, &amp; Senjata).
    /// Pemain menarik garis lurus (horizontal/vertikal) untuk men-dekripsi 6 kode rahasia dan meraih +$200 Cash + 2 Event Tokens.
    /// </summary>
    public sealed class SignalDecryptEvent : EventMinigameBase
    {
        public const int GridSize = 9;
        public const int TargetWordCount = 6;
        public const int RewardCash = 200;
        public const int RewardTokens = 2;

        private static readonly string[] WordBank =
        {
            "ALEKK", "ERIKA", "HANK", "LUNA", "NOVA", "VEX", "REX",
            "TOXIC", "AXE", "KATANA", "BOSS", "RIOT", "WALKER",
            "RUNNER", "HAZMAT", "MEDKIT", "AMMO", "VULCAN", "HEAVY", "ZOMBIE"
        };

        private readonly char[,] _grid = new char[GridSize, GridSize];
        private readonly bool[,] _foundCells = new bool[GridSize, GridSize];
        private readonly List<PlacedWord> _words = new List<PlacedWord>(TargetWordCount);
        private readonly System.Random _rng = new System.Random();

        private int _hintRow = -1;
        private int _hintCol = -1;
        private bool _puzzleCompleted;

        public override string EventId => "signal_decrypt";
        public override string DisplayName => "SIGNAL DECRYPT";

        public int FoundCount
        {
            get
            {
                int c = 0;
                for (int i = 0; i < _words.Count; i++) if (_words[i].Found) c++;
                return c;
            }
        }

        public int TotalWords => _words.Count;
        public int HintRow => _hintRow;
        public int HintCol => _hintCol;
        public bool IsPuzzleCompleted => _puzzleCompleted;

        public sealed class PlacedWord
        {
            public string Word;
            public int StartRow;
            public int StartCol;
            public int DeltaRow;
            public int DeltaCol;
            public bool Found;
        }

        public SignalDecryptEvent()
        {
            StartGame();
        }

        public char GetLetter(int r, int c)
        {
            if (r < 0 || r >= GridSize || c < 0 || c >= GridSize) return ' ';
            return _grid[r, c];
        }

        public bool IsCellFound(int r, int c)
        {
            if (r < 0 || r >= GridSize || c < 0 || c >= GridSize) return false;
            return _foundCells[r, c];
        }

        public PlacedWord GetWord(int index)
        {
            if (index < 0 || index >= _words.Count) return null;
            return _words[index];
        }

        // 4 arah penempatan kata: Horizontal (→), Vertikal (↓), Diagonal Turun (\), Diagonal Naik (/)
        private static readonly int[] DirR = { 0, 1, 1, -1 };
        private static readonly int[] DirC = { 1, 0, 1, 1 };

        public override void StartGame()
        {
            GeneratePuzzle();
            IsRunning = true;
            _puzzleCompleted = false;
            _hintRow = -1;
            _hintCol = -1;
            StatusMessage = "Drag horizontally, vertically, or diagonally (/ \\) to decrypt 6 codes!";
        }

        public override void ResetGame()
        {
            StartGame();
        }

        /// <summary>Menyorot huruf pertama dari salah satu kata yang belum ditemukan.</summary>
        public bool TriggerHint()
        {
            for (int i = 0; i < _words.Count; i++)
            {
                if (_words[i].Found) continue;
                _hintRow = _words[i].StartRow;
                _hintCol = _words[i].StartCol;
                StatusMessage = $"HINT: Look for {_words[i].Word} starting at highlighted letter!";
                return true;
            }
            return false;
        }

        /// <summary>
        /// Mengambil daftar koordinat garis lurus antara (r0,c0) dan (r1,c1) pada 8 arah kompas:
        /// horizontal (← →), vertikal (↑ ↓), diagonal (\), dan diagonal (/).
        /// </summary>
        public static List<Vector2Int> GetLineCells(int r0, int c0, int r1, int c1)
        {
            var list = new List<Vector2Int>();
            int dr = r1 - r0;
            int dc = c1 - c0;
            int adr = Mathf.Abs(dr);
            int adc = Mathf.Abs(dc);
            if (adr == 0 && adc == 0)
            {
                list.Add(new Vector2Int(r0, c0));
                return list;
            }

            // Batas oktan 22.5 derajat (tan 22.5° ≈ 0.4142): jika rasio min/max >= 0.4142 -> kunci ke diagonal 45° (/ atau \)!
            int stepR, stepC, len;
            if (adr > 0 && adc > 0 && Mathf.Min(adr, adc) >= Mathf.Max(adr, adc) * 0.4142f)
            {
                stepR = dr > 0 ? 1 : -1;
                stepC = dc > 0 ? 1 : -1;
                len = Mathf.Max(adr, adc);
            }
            else if (adr >= adc)
            {
                stepR = dr > 0 ? 1 : -1;
                stepC = 0;
                len = adr;
            }
            else
            {
                stepR = 0;
                stepC = dc > 0 ? 1 : -1;
                len = adc;
            }

            for (int i = 0; i <= len; i++)
            {
                int rr = r0 + i * stepR;
                int cc = c0 + i * stepC;
                if (rr < 0 || rr >= GridSize || cc < 0 || cc >= GridSize) break;
                list.Add(new Vector2Int(rr, cc));
            }
            return list;
        }

        /// <summary>Memvalidasi rentang huruf yang ditarik pemain. Mengembalikan true jika cocok dengan salah satu kata target.</summary>
        public bool TrySubmitSelection(int r0, int c0, int r1, int c1, out string matchedWord)
        {
            matchedWord = null;
            if (!IsRunning || _puzzleCompleted) return false;

            List<Vector2Int> cells = GetLineCells(r0, c0, r1, c1);
            if (cells.Count < 3) return false;

            char[] buf = new char[cells.Count];
            char[] rev = new char[cells.Count];
            for (int i = 0; i < cells.Count; i++)
            {
                char ch = GetLetter(cells[i].x, cells[i].y);
                buf[i] = ch;
                rev[cells.Count - 1 - i] = ch;
            }
            string forward = new string(buf);
            string backward = new string(rev);

            for (int i = 0; i < _words.Count; i++)
            {
                PlacedWord pw = _words[i];
                if (pw.Found) continue;
                if (pw.Word == forward || pw.Word == backward)
                {
                    pw.Found = true;
                    matchedWord = pw.Word;
                    for (int k = 0; k < cells.Count; k++)
                        _foundCells[cells[k].x, cells[k].y] = true;
                    if (_hintRow == pw.StartRow && _hintCol == pw.StartCol) { _hintRow = -1; _hintCol = -1; }

                    if (FoundCount >= _words.Count)
                    {
                        _puzzleCompleted = true;
                        IsRunning = false;
                        string summary = $"SIGNAL DECRYPTED! +${RewardCash} CASH • +{RewardTokens} TOKENS";
                        StatusMessage = summary;
                        EmitReward(RewardCash, RewardTokens, summary);
                    }
                    else
                    {
                        StatusMessage = $"CODE FOUND: {matchedWord}! ({FoundCount}/{_words.Count})";
                    }
                    return true;
                }
            }
            return false;
        }

        private void GeneratePuzzle()
        {
            _words.Clear();
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                {
                    _grid[r, c] = '\0';
                    _foundCells[r, c] = false;
                }

            var pool = new List<string>(WordBank);
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                string tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
            }

            // Rencanakan komposisi 4 arah (→, ↓, \, /) supaya tiap puzzle PASTI punya kata diagonal / dan \ !
            int[] dirPlan = { 0, 1, 2, 3, 2, 3 };
            for (int i = dirPlan.Length - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                int tmp = dirPlan[i]; dirPlan[i] = dirPlan[j]; dirPlan[j] = tmp;
            }

            foreach (string w in pool)
            {
                if (_words.Count >= TargetWordCount) break;
                if (w.Length > GridSize) continue;
                int prefDir = dirPlan[_words.Count % dirPlan.Length];
                if (TryPlaceWord(w, prefDir)) continue;
            }

            // Fill remaining blanks with uppercase letters
            for (int r = 0; r < GridSize; r++)
                for (int c = 0; c < GridSize; c++)
                    if (_grid[r, c] == '\0')
                        _grid[r, c] = (char)('A' + _rng.Next(26));
        }

        private bool TryPlaceWord(string word, int preferredDir = -1)
        {
            for (int attempt = 0; attempt < 90; attempt++)
            {
                // 45 percobaan awal memprioritaskan arah target (supaya diagonal / dan \ terjamin muncul),
                // sisanya bebas memilih 1 dari 4 arah agar semua 6 kata selalu masuk rapi!
                int dirIdx = (preferredDir >= 0 && attempt < 45) ? preferredDir : _rng.Next(4);
                int dr = DirR[dirIdx];
                int dc = DirC[dirIdx];

                int minR = dr < 0 ? word.Length - 1 : 0;
                int maxR = dr > 0 ? GridSize - word.Length : GridSize - 1;
                int minC = dc < 0 ? word.Length - 1 : 0;
                int maxC = dc > 0 ? GridSize - word.Length : GridSize - 1;
                if (minR > maxR || minC > maxC) continue;

                int sr = _rng.Next(minR, maxR + 1);
                int sc = _rng.Next(minC, maxC + 1);

                bool fits = true;
                for (int k = 0; k < word.Length; k++)
                {
                    char cur = _grid[sr + k * dr, sc + k * dc];
                    if (cur != '\0' && cur != word[k]) { fits = false; break; }
                }
                if (!fits) continue;

                for (int k = 0; k < word.Length; k++)
                    _grid[sr + k * dr, sc + k * dc] = word[k];

                _words.Add(new PlacedWord { Word = word, StartRow = sr, StartCol = sc, DeltaRow = dr, DeltaCol = dc });
                return true;
            }
            return false;
        }
    }
}
