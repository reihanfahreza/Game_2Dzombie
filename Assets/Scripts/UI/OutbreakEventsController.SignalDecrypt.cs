using System.Collections.Generic;
using UnityEngine;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Presenter Tab 1: SIGNAL DECRYPT (Word Radar 9x9 — 4 Arah)]
    /// Menangani interaksi tarik-garis (horizontal, vertikal, diagonal / dan \), mode 2-klik,
    /// tombol Hint, tombol New Puzzle, serta pewarnaan sel radar 9x9 dan daftar 6 kode target.
    /// </summary>
    public sealed partial class OutbreakEventsController
    {
        public void OnWordHintClicked()
        {
            if (_wordGame.TriggerHint()) uiManager?.PlayClickSFX();
            else uiManager?.PlayErrorSFX();
            RefreshWordView();
        }

        public void OnWordNewPuzzleClicked()
        {
            uiManager?.PlayClickSFX();
            _isDraggingWord = false;
            _clickAnchorR = _clickAnchorC = -1;
            _wordGame.StartGame();
            RefreshWordView();
        }

        public void OnWordCellPointerDown(int r, int c)
        {
            if (!_wordGame.IsRunning) return;

            // Mode 2-Klik: jika pemain sebelumnya sudah memilih huruf awal lalu mengklik huruf akhir!
            if (_clickAnchorR >= 0 && (_clickAnchorR != r || _clickAnchorC != c))
            {
                bool matched = _wordGame.TrySubmitSelection(_clickAnchorR, _clickAnchorC, r, c, out _);
                _clickAnchorR = _clickAnchorC = -1;
                if (matched)
                {
                    uiManager?.PlayPurchaseSFX();
                    _isDraggingWord = false;
                    RefreshWordView();
                    return;
                }
            }

            _isDraggingWord = true;
            _dragStartR = r; _dragStartC = c;
            _dragCurR = r; _dragCurC = c;
            uiManager?.PlayClickSFX();
            RefreshWordView();
        }

        public void OnWordCellPointerEnter(int r, int c)
        {
            if (!_isDraggingWord) return;
            _dragCurR = r; _dragCurC = c;
            RefreshWordView();
        }

        public void OnWordCellPointerUp(int r, int c)
        {
            if (!_isDraggingWord) return;
            _isDraggingWord = false;

            // Gunakan _dragCurR/_dragCurC terakhir dari OnPointerEnter (bukan r/c OnPointerUp yang selalu sel awal)
            if (_dragStartR == _dragCurR && _dragStartC == _dragCurC)
            {
                _clickAnchorR = _dragStartR;
                _clickAnchorC = _dragStartC;
            }
            else
            {
                _clickAnchorR = _clickAnchorC = -1;
                if (_wordGame.TrySubmitSelection(_dragStartR, _dragStartC, _dragCurR, _dragCurC, out _))
                    uiManager?.PlayPurchaseSFX();
                else
                    uiManager?.PlayErrorSFX();
            }

            _dragStartR = _dragStartC = _dragCurR = _dragCurC = -1;
            RefreshWordView();
        }

        private void RefreshWordView()
        {
            HashSet<int> dragSet = null;
            if (_isDraggingWord && _dragStartR >= 0)
            {
                dragSet = new HashSet<int>();
                List<Vector2Int> line = SignalDecryptEvent.GetLineCells(_dragStartR, _dragStartC, _dragCurR, _dragCurC);
                for (int i = 0; i < line.Count; i++)
                    dragSet.Add(line[i].x * SignalDecryptEvent.GridSize + line[i].y);
            }
            else if (_clickAnchorR >= 0)
            {
                dragSet = new HashSet<int> { _clickAnchorR * SignalDecryptEvent.GridSize + _clickAnchorC };
            }

            if (wordCellBgImages != null)
            {
                for (int r = 0; r < SignalDecryptEvent.GridSize; r++)
                {
                    for (int c = 0; c < SignalDecryptEvent.GridSize; c++)
                    {
                        int idx = r * SignalDecryptEvent.GridSize + c;
                        if (idx >= wordCellBgImages.Length) break;

                        bool inDrag = dragSet != null && dragSet.Contains(idx);
                        bool found = _wordGame.IsCellFound(r, c);
                        bool hint = (r == _wordGame.HintRow && c == _wordGame.HintCol);

                        Color bg = inDrag ? ColGold : (hint ? new Color(0.45f, 0.35f, 0.05f, 1f) : (found ? ColCellFoundBg : ColCellIdle));
                        Color bd = inDrag ? ColInk : (hint ? ColGold : (found ? ColGreen : ColCellBorderIdle));
                        Color tc = inDrag ? ColInk : (found ? ColGreenBright : (hint ? ColGold : new Color(0.88f, 0.88f, 0.90f, 1f)));

                        if (wordCellBgImages[idx] != null) wordCellBgImages[idx].color = bg;
                        if (wordCellBorderImages != null && idx < wordCellBorderImages.Length && wordCellBorderImages[idx] != null)
                            wordCellBorderImages[idx].color = bd;
                        if (wordCellTexts != null && idx < wordCellTexts.Length && wordCellTexts[idx] != null)
                        {
                            wordCellTexts[idx].text = _wordGame.GetLetter(r, c).ToString();
                            wordCellTexts[idx].color = tc;
                        }
                    }
                }
            }

            if (wordFoundCountText != null)
                wordFoundCountText.text = $"{_wordGame.FoundCount} / {_wordGame.TotalWords} {Tr("FOUND")}";
            if (wordStatusText != null)
                wordStatusText.text = Tr(_wordGame.StatusMessage);

            if (wordListTexts != null)
            {
                for (int i = 0; i < wordListTexts.Length; i++)
                {
                    SignalDecryptEvent.PlacedWord pw = _wordGame.GetWord(i);
                    if (pw == null) continue;
                    if (wordListTexts[i] != null)
                    {
                        wordListTexts[i].text = pw.Found ? $"<s>{pw.Word}</s>" : pw.Word;
                        wordListTexts[i].color = pw.Found ? ColGreenBright : Color.white;
                    }
                    if (wordListBgImages != null && i < wordListBgImages.Length && wordListBgImages[i] != null)
                        wordListBgImages[i].color = pw.Found ? new Color(0.11f, 0.25f, 0.09f, 1f) : ColCellIdle;
                    if (wordListBorderImages != null && i < wordListBorderImages.Length && wordListBorderImages[i] != null)
                        wordListBorderImages[i].color = pw.Found ? ColGreen : ColCellBorderIdle;
                }
            }
        }
    }
}
