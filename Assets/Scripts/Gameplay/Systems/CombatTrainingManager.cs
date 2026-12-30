using System;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Materi Minggu 10 TP304]
    /// Mengelola 4 langkah Tutorial Latihan Tempur Interaktif untuk pemain baru:
    /// - Langkah 0: Gerak menggunakan WASD / Panah
    /// - Langkah 1: Tembak 3 target zombie latihan
    /// - Langkah 2: Isi ulang peluru (Reload tombol R)
    /// - Langkah 3: Gunakan Medkit (E) dan Kotak Peluru (Q)
    /// - Langkah 4: Selesai dan pindah ke Tur Markas (Lobby Tour)
    /// </summary>
    public sealed class CombatTrainingManager
    {
        public const float MoveTargetPixels = 220f;
        public const int KillTargetCount = 3;

        private bool _isActive;
        private int _step;
        private float _movedDistance;
        private int _kills;
        private int _spawnedTargets;
        private bool _healedDone;
        private bool _ammoBoxDone;
        private float _completionDelayTimer;

        public bool IsActive => _isActive;
        public int CurrentStep => _step;
        public bool IsHealDone => _healedDone;
        public bool IsAmmoBoxDone => _ammoBoxDone;
        public float OverallProgress => Mathf.Clamp01(_step / 4f);

        public event Action<int> StepAdvanced;
        public event Action<int, float, string, bool, bool> ProgressChanged;
        public event Action TrainingCompleted;

        /// <summary>Memulai sesi tutorial tempur dari langkah 0.</summary>
        public void StartTraining()
        {
            _isActive = true;
            _step = 0;
            _movedDistance = 0f;
            _kills = 0;
            _spawnedTargets = 0;
            _healedDone = false;
            _ammoBoxDone = false;
            _completionDelayTimer = 0f;
            EmitProgress();
        }

        /// <summary>Menghentikan sesi tutorial tempur (saat selesai atau di-skip pemain).</summary>
        public void StopTraining()
        {
            _isActive = false;
        }

        /// <summary>Menentukan apakah spawner perlu memunculkan zombie target latihan.</summary>
        public bool ShouldSpawnTrainingTarget()
        {
            return _isActive && _step == 1 && _spawnedTargets < KillTargetCount;
        }

        public void RegisterTargetSpawned() => _spawnedTargets++;

        /// <summary>Mencatat jarak gerak player untuk menyelesaikan Langkah 0 (WASD).</summary>
        public void RecordMovement(float distancePixels, IAudioService audio)
        {
            if (!_isActive || _step != 0 || distancePixels <= 0f) return;

            _movedDistance += distancePixels;
            if (_movedDistance >= MoveTargetPixels)
            {
                AdvanceToStep(1, audio);
            }
            else
            {
                EmitProgress();
            }
        }

        /// <summary>Mencatat kill target latihan untuk menyelesaikan Langkah 1 (Tembak 3 target).</summary>
        public void RecordTargetKilled(IAudioService audio)
        {
            if (!_isActive) return;

            _kills++;
            if (_step == 1 && _kills >= KillTargetCount)
            {
                AdvanceToStep(2, audio);
            }
            else
            {
                EmitProgress();
            }
        }

        /// <summary>Mencatat aksi reload untuk menyelesaikan Langkah 2 (Tekan R).</summary>
        public void RecordReloadStarted(IAudioService audio)
        {
            if (!_isActive || _step != 2) return;
            AdvanceToStep(3, audio);
        }

        /// <summary>Mencatat pemakaian Medkit pada Langkah 3 (Tekan E).</summary>
        public void RecordHealUsed(IAudioService audio)
        {
            if (!_isActive || _step != 3) return;
            _healedDone = true;
            if (_healedDone && _ammoBoxDone) AdvanceToStep(4, audio);
            else EmitProgress();
        }

        /// <summary>Mencatat pemakaian Ammo Box pada Langkah 3 (Tekan Q).</summary>
        public void RecordAmmoBoxUsed(IAudioService audio)
        {
            if (!_isActive || _step != 3) return;
            _ammoBoxDone = true;
            if (_healedDone && _ammoBoxDone) AdvanceToStep(4, audio);
            else EmitProgress();
        }

        /// <summary>Menghitung jeda singkat setelah Langkah 4 selesai sebelum pindah ke Lobby Tour.</summary>
        public void TickCompletion(float deltaTime)
        {
            if (!_isActive || _step != 4) return;
            _completionDelayTimer -= deltaTime;
            if (_completionDelayTimer <= 0f)
            {
                StopTraining();
                TrainingCompleted?.Invoke();
            }
        }

        private void AdvanceToStep(int nextStep, IAudioService audio)
        {
            _step = nextStep;
            audio?.PlayHealSfx();

            if (_step == 1)
            {
                _kills = 0;
                _spawnedTargets = 0;
            }
            else if (_step == 3)
            {
                _healedDone = false;
                _ammoBoxDone = false;
            }
            else if (_step == 4)
            {
                _completionDelayTimer = 1.9f;
                audio?.PlayWinSfx();
            }

            StepAdvanced?.Invoke(_step);
            EmitProgress();
        }

        /// <summary>Mengirim data progress langkah saat ini ke UI overlay tutorial.</summary>
        public void EmitProgress()
        {
            if (!_isActive) return;

            float prog;
            string counter;
            switch (_step)
            {
                case 0:
                    prog = Mathf.Clamp01(_movedDistance / MoveTargetPixels);
                    counter = $"{Mathf.RoundToInt(prog * 100f)}%";
                    break;
                case 1:
                    prog = Mathf.Clamp01((float)_kills / KillTargetCount);
                    counter = $"{_kills} / {KillTargetCount}";
                    break;
                case 2:
                    prog = 0f;
                    counter = "0 / 1";
                    break;
                case 3:
                    int done = (_healedDone ? 1 : 0) + (_ammoBoxDone ? 1 : 0);
                    prog = done * 0.5f;
                    counter = $"{done} / 2";
                    break;
                default:
                    prog = 1f;
                    counter = "OK";
                    break;
            }

            ProgressChanged?.Invoke(_step, prog, counter, _healedDone, _ammoBoxDone);
        }
    }
}
