using System;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Encapsulation &amp; Immutable Value Model]
    /// Paket hadiah yang diberikan setelah pemain menyelesaikan satu ronde minigame Event.
    /// </summary>
    public readonly struct EventRewardPayload
    {
        public int Cash { get; }
        public int Tokens { get; }
        public string Summary { get; }

        public EventRewardPayload(int cash, int tokens, string summary)
        {
            Cash = cash < 0 ? 0 : cash;
            Tokens = tokens < 0 ? 0 : tokens;
            Summary = summary ?? string.Empty;
        }
    }

    /// <summary>
    /// [OOP: Interface / Abstraction — Materi Minggu 7 TP304]
    /// Kontrak perilaku standar bagi seluruh minigame di dalam OUTBREAK Events Hub
    /// (Deadeye Range, Signal Decrypt, Outbreak Grid).
    /// </summary>
    public interface IEventMinigame
    {
        string EventId { get; }
        string DisplayName { get; }
        bool IsRunning { get; }

        event Action<EventRewardPayload> RewardEarned;

        void StartGame();
        void ResetGame();
        void Tick(float deltaTime);
    }
}
