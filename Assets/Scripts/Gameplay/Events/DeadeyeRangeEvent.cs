using System;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    public enum RangeTargetKind
    {
        None = 0,
        Walker = 1,
        Runner = 2,
        ToxicBonus = 3,
        SurvivorDecoy = 4
    }

    public struct RangeTargetSlot
    {
        public bool Active;
        public RangeTargetKind Kind;
        public float NormX;
        public float NormY;
        public float TimeRemaining;
        public float TotalLifetime;
    }

    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass EventMinigameBase #1]
    /// Minigame 1: DEADEYE RANGE — 30 detik latihan tembak zombie pop-up (Walker, Runner, Toxic Bonus)
    /// sembari menghindari umpan Helm Survivor (-50 penalti). Mendukung 3 tingkat kesulitan: Easy / Normal / Hard.
    /// </summary>
    public sealed class DeadeyeRangeEvent : EventMinigameBase
    {
        public const int MaxSlots = 4;
        public const float RoundDuration = 30f;

        private readonly RangeTargetSlot[] _slots = new RangeTargetSlot[MaxSlots];
        private readonly System.Random _rng = new System.Random();

        private int _difficulty = 1; // 0=Easy, 1=Normal, 2=Hard
        private float _timeRemaining = RoundDuration;
        private float _spawnCooldown;
        private int _score;
        private int _combo;
        private int _bestScore;
        private int _hits;
        private int _shots;

        public override string EventId => "deadeye_range";
        public override string DisplayName => "DEADEYE RANGE";

        public int Difficulty => _difficulty;
        public float TimeRemaining => _timeRemaining;
        public int Score => _score;
        public int Combo => _combo;
        public int BestScore => _bestScore;
        public int AccuracyPercent => _shots <= 0 ? 100 : Mathf.Clamp(Mathf.RoundToInt((_hits * 100f) / _shots), 0, 100);

        public string CurrentRank
        {
            get
            {
                if (_score >= 1600) return "S";
                if (_score >= 1100) return "A";
                if (_score >= 600) return "B";
                return "C";
            }
        }

        public RangeTargetSlot GetSlot(int index)
        {
            if (index < 0 || index >= _slots.Length) return default;
            return _slots[index];
        }

        public static int GetRewardCash(int diff) => diff == 0 ? 150 : (diff == 2 ? 400 : 250);
        public static int GetRewardTokens(int diff) => diff == 0 ? 1 : (diff == 2 ? 3 : 2);
        public static int GetTargetScore(int diff) => diff == 0 ? 400 : (diff == 2 ? 800 : 600);

        public void SetDifficulty(int diff)
        {
            if (IsRunning) return;
            _difficulty = Mathf.Clamp(diff, 0, 2);
        }

        public override void StartGame()
        {
            ClearSlots();
            IsRunning = true;
            _timeRemaining = RoundDuration;
            _score = 0;
            _combo = 0;
            _hits = 0;
            _shots = 0;
            _spawnCooldown = 0.1f;
            StatusMessage = "Shoot zombies! Avoid Survivor Helmets!";
            // Spawn 2 targets immediately for instant action
            SpawnNextTarget();
            SpawnNextTarget();
        }

        public override void ResetGame()
        {
            IsRunning = false;
            ClearSlots();
            _timeRemaining = RoundDuration;
            _score = 0;
            _combo = 0;
            _hits = 0;
            _shots = 0;
            StatusMessage = "Select difficulty and press PLAY RANGE!";
        }

        public override void Tick(float deltaTime)
        {
            if (!IsRunning) return;

            _timeRemaining -= deltaTime;
            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                FinishRound();
                return;
            }

            for (int i = 0; i < _slots.Length; i++)
            {
                if (!_slots[i].Active) continue;
                _slots[i].TimeRemaining -= deltaTime;
                if (_slots[i].TimeRemaining <= 0f)
                {
                    if (_slots[i].Kind != RangeTargetKind.SurvivorDecoy) _combo = 0;
                    _slots[i].Active = false;
                    _slots[i].Kind = RangeTargetKind.None;
                }
            }

            _spawnCooldown -= deltaTime;
            if (_spawnCooldown <= 0f)
            {
                SpawnNextTarget();
                _spawnCooldown = _difficulty == 0 ? 0.92f : (_difficulty == 2 ? 0.48f : 0.68f);
            }
        }

        /// <summary>Dipanggil saat pemain mengklik salah satu target pop-up. Mengembalikan perubahan skor (+100/+200/-50).</summary>
        public int ClickTarget(int slotIndex, out RangeTargetKind hitKind)
        {
            hitKind = RangeTargetKind.None;
            if (!IsRunning || slotIndex < 0 || slotIndex >= _slots.Length) return 0;
            if (!_slots[slotIndex].Active) return 0;

            _shots++;
            hitKind = _slots[slotIndex].Kind;
            _slots[slotIndex].Active = false;
            _slots[slotIndex].Kind = RangeTargetKind.None;

            if (hitKind == RangeTargetKind.SurvivorDecoy)
            {
                _combo = 0;
                _score = Mathf.Max(0, _score - 50);
                StatusMessage = "SURVIVOR HIT! -50 PENALTY";
                return -50;
            }

            _hits++;
            _combo++;
            int basePts = hitKind == RangeTargetKind.ToxicBonus ? 200 : 100;
            int comboBonus = Mathf.Min(50, (_combo - 1) * 10);
            int gained = basePts + comboBonus;
            _score += gained;
            if (_score > _bestScore) _bestScore = _score;
            StatusMessage = hitKind == RangeTargetKind.ToxicBonus ? $"+{gained} TOXIC BONUS!" : $"+{gained} KILL! (x{_combo})";
            return gained;
        }

        public void RecordMissedShot()
        {
            if (!IsRunning) return;
            _shots++;
            _combo = 0;
        }

        private void FinishRound()
        {
            IsRunning = false;
            ClearSlots();
            if (_score > _bestScore) _bestScore = _score;

            int minScore = GetTargetScore(_difficulty);
            if (_score >= minScore)
            {
                int cash = GetRewardCash(_difficulty);
                int tokens = GetRewardTokens(_difficulty);
                string summary = $"RANGE CLEAR (RANK {CurrentRank})! +${cash} CASH • +{tokens} TOKEN";
                StatusMessage = summary;
                EmitReward(cash, tokens, summary);
            }
            else
            {
                StatusMessage = $"SCORE {_score} / {minScore} NEEDED — TRY AGAIN!";
            }
        }

        private void SpawnNextTarget()
        {
            int freeSlot = -1;
            int start = _rng.Next(_slots.Length);
            for (int k = 0; k < _slots.Length; k++)
            {
                int idx = (start + k) % _slots.Length;
                if (!_slots[idx].Active) { freeSlot = idx; break; }
            }
            if (freeSlot < 0) return;

            // Choose normalized position strictly clear of top HUD chips (ny >= 0.36) and bottom rule bar (ny <= 0.72)
            float nx = 0.14f + (float)_rng.NextDouble() * 0.72f;
            float ny = 0.36f + (float)_rng.NextDouble() * 0.36f;
            for (int tries = 0; tries < 8; tries++)
            {
                bool overlap = false;
                for (int j = 0; j < _slots.Length; j++)
                {
                    if (!_slots[j].Active) continue;
                    float dx = nx - _slots[j].NormX;
                    float dy = ny - _slots[j].NormY;
                    if (dx * dx + dy * dy < 0.045f) { overlap = true; break; }
                }
                if (!overlap) break;
                nx = 0.14f + (float)_rng.NextDouble() * 0.72f;
                ny = 0.36f + (float)_rng.NextDouble() * 0.36f;
            }

            int roll = _rng.Next(100);
            RangeTargetKind kind = roll < 20 ? RangeTargetKind.ToxicBonus
                : (roll < 36 ? RangeTargetKind.SurvivorDecoy
                : (roll < 68 ? RangeTargetKind.Walker : RangeTargetKind.Runner));

            float life = _difficulty == 0 ? 2.2f : (_difficulty == 2 ? 1.2f : 1.65f);
            if (kind == RangeTargetKind.ToxicBonus) life *= 0.85f;

            _slots[freeSlot] = new RangeTargetSlot
            {
                Active = true,
                Kind = kind,
                NormX = nx,
                NormY = ny,
                TimeRemaining = life,
                TotalLifetime = life
            };
        }

        private void ClearSlots()
        {
            for (int i = 0; i < _slots.Length; i++)
                _slots[i] = default;
        }
    }
}
