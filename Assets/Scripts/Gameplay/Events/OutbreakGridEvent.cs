using System;
using System.Collections.Generic;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    public enum GridMark
    {
        Empty = 0,
        Survivor = 1,
        ZombieAi = 2
    }

    public enum GridRoundOutcome
    {
        Ongoing = 0,
        SurvivorWonRound = 1,
        ZombieWonRound = 2,
        Draw = 3,
        SurvivorWonMatch = 4,
        ZombieWonMatch = 5
    }

    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass EventMinigameBase #3]
    /// Minigame 3: OUTBREAK GRID (Best-of-3) — Duel taktis 3x3 antara Helm Survivor vs Zombie AI.
    /// Memenangkan 2 ronde (Bo3) memberikan +$150 Cash + 1 Event Token.
    /// </summary>
    public sealed class OutbreakGridEvent : EventMinigameBase
    {
        public const int RewardCash = 150;
        public const int RewardTokens = 1;

        private static readonly int[][] WinLines =
        {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 }
        };

        private readonly GridMark[] _board = new GridMark[9];
        private readonly System.Random _rng = new System.Random();

        private int _survivorWins;
        private int _aiWins;
        private int _roundNumber = 1;
        private bool _waitingForAi;
        private int[] _winningLine;
        private GridRoundOutcome _lastOutcome = GridRoundOutcome.Ongoing;

        public override string EventId => "outbreak_grid";
        public override string DisplayName => "OUTBREAK GRID";

        public int SurvivorWins => _survivorWins;
        public int AiWins => _aiWins;
        public int RoundNumber => _roundNumber;
        public bool WaitingForAi => _waitingForAi;
        public GridRoundOutcome LastOutcome => _lastOutcome;

        public OutbreakGridEvent()
        {
            StartGame();
        }

        public GridMark GetCell(int idx)
        {
            if (idx < 0 || idx >= _board.Length) return GridMark.Empty;
            return _board[idx];
        }

        public bool IsWinningCell(int idx)
        {
            if (_winningLine == null) return false;
            for (int i = 0; i < _winningLine.Length; i++)
                if (_winningLine[i] == idx) return true;
            return false;
        }

        public override void StartGame()
        {
            _survivorWins = 0;
            _aiWins = 0;
            _roundNumber = 1;
            StartNextRound();
        }

        public override void ResetGame()
        {
            StartGame();
        }

        public void StartNextRound()
        {
            for (int i = 0; i < _board.Length; i++) _board[i] = GridMark.Empty;
            _winningLine = null;
            _waitingForAi = false;
            _lastOutcome = GridRoundOutcome.Ongoing;
            IsRunning = true;
            StatusMessage = $"ROUND {_roundNumber} (Bo3) — YOUR TURN!";
        }

        /// <summary>Dipanggil saat pemain berpindah tab/menutup popup ketika AI sedang berpikir agar papan tidak terkunci permanen.</summary>
        public void CancelPendingAiTurn()
        {
            if (_waitingForAi)
            {
                ExecuteAiMove();
            }
            else if (!IsRunning && _lastOutcome != GridRoundOutcome.SurvivorWonMatch && _lastOutcome != GridRoundOutcome.ZombieWonMatch)
            {
                StartNextRound();
            }
        }

        public bool TryPlayerMove(int cellIndex, out GridRoundOutcome outcome)
        {
            outcome = _lastOutcome;
            if (!IsRunning || _waitingForAi) return false;
            if (cellIndex < 0 || cellIndex >= _board.Length || _board[cellIndex] != GridMark.Empty) return false;

            _board[cellIndex] = GridMark.Survivor;
            outcome = EvaluateBoard();
            _lastOutcome = outcome;

            if (outcome == GridRoundOutcome.Ongoing)
            {
                _waitingForAi = true;
                StatusMessage = "ZOMBIE AI THINKING...";
            }
            return true;
        }

        public GridRoundOutcome ExecuteAiMove()
        {
            if (!IsRunning || !_waitingForAi) return _lastOutcome;
            _waitingForAi = false;

            int move = ChooseAiCell();
            if (move >= 0) _board[move] = GridMark.ZombieAi;

            _lastOutcome = EvaluateBoard();
            if (_lastOutcome == GridRoundOutcome.Ongoing)
                StatusMessage = $"ROUND {_roundNumber} (Bo3) — YOUR TURN!";
            return _lastOutcome;
        }

        private GridRoundOutcome EvaluateBoard()
        {
            if (HasWon(GridMark.Survivor, out int[] sLine))
            {
                _winningLine = sLine;
                _survivorWins++;
                IsRunning = false;
                if (_survivorWins >= 2)
                {
                    string summary = $"SURVIVOR WIN!  +${RewardCash} CASH  •  +{RewardTokens} TOKEN";
                    StatusMessage = summary;
                    EmitReward(RewardCash, RewardTokens, summary);
                    return GridRoundOutcome.SurvivorWonMatch;
                }
                _roundNumber++;
                StatusMessage = $"ROUND WON! ({_survivorWins}-{_aiWins}) — NEXT ROUND...";
                return GridRoundOutcome.SurvivorWonRound;
            }

            if (HasWon(GridMark.ZombieAi, out int[] aLine))
            {
                _winningLine = aLine;
                _aiWins++;
                IsRunning = false;
                if (_aiWins >= 2)
                {
                    StatusMessage = "ZOMBIE AI WON THE MATCH — PLAY AGAIN!";
                    return GridRoundOutcome.ZombieWonMatch;
                }
                _roundNumber++;
                StatusMessage = $"ZOMBIE TOOK ROUND ({_survivorWins}-{_aiWins}) — FIGHT BACK!";
                return GridRoundOutcome.ZombieWonRound;
            }

            bool anyEmpty = false;
            for (int i = 0; i < _board.Length; i++) if (_board[i] == GridMark.Empty) { anyEmpty = true; break; }
            if (!anyEmpty)
            {
                IsRunning = false;
                StatusMessage = "DRAW ROUND! REMATCHING...";
                return GridRoundOutcome.Draw;
            }

            return GridRoundOutcome.Ongoing;
        }

        private int ChooseAiCell()
        {
            var empties = new List<int>(9);
            for (int i = 0; i < _board.Length; i++) if (_board[i] == GridMark.Empty) empties.Add(i);
            if (empties.Count == 0) return -1;

            // 1. Take immediate win
            int win = FindFinishingMove(GridMark.ZombieAi);
            if (win >= 0) return win;

            // 2. Block player's immediate win (82% accuracy so skilled player can outplay)
            int block = FindFinishingMove(GridMark.Survivor);
            if (block >= 0 && _rng.Next(100) < 82) return block;

            // 3. Center preference
            if (_board[4] == GridMark.Empty && _rng.Next(100) < 70) return 4;

            // 4. Random open cell
            return empties[_rng.Next(empties.Count)];
        }

        private int FindFinishingMove(GridMark mark)
        {
            foreach (int[] line in WinLines)
            {
                int count = 0, emptyIdx = -1;
                for (int k = 0; k < 3; k++)
                {
                    if (_board[line[k]] == mark) count++;
                    else if (_board[line[k]] == GridMark.Empty) emptyIdx = line[k];
                }
                if (count == 2 && emptyIdx >= 0) return emptyIdx;
            }
            return -1;
        }

        private bool HasWon(GridMark mark, out int[] winningLine)
        {
            foreach (int[] line in WinLines)
            {
                if (_board[line[0]] == mark && _board[line[1]] == mark && _board[line[2]] == mark)
                {
                    winningLine = line;
                    return true;
                }
            }
            winningLine = null;
            return false;
        }
    }
}
