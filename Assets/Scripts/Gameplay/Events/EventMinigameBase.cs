using System;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Abstract Class &amp; Inheritance — Materi Minggu 6 TP304]
    /// Kelas induk abstrak untuk semua minigame Event di OUTBREAK Events Hub.
    /// Mengelola siklus hidup dasar (IsRunning, StatusMessage) dan pemancaran event hadiah.
    /// </summary>
    public abstract class EventMinigameBase : IEventMinigame
    {
        public abstract string EventId { get; }
        public abstract string DisplayName { get; }

        public bool IsRunning { get; protected set; }
        public string StatusMessage { get; protected set; } = string.Empty;

        public event Action<EventRewardPayload> RewardEarned;

        public abstract void StartGame();
        public abstract void ResetGame();

        public virtual void Tick(float deltaTime)
        {
        }

        protected void EmitReward(int cash, int tokens, string summary)
        {
            RewardEarned?.Invoke(new EventRewardPayload(cash, tokens, summary));
        }
    }
}
