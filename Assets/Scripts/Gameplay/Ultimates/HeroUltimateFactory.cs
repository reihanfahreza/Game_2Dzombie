using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Factory Pattern — Memisahkan Pembuatan Objek Skill Ultimate]
    /// Menciptakan instance subclass <see cref="HeroUltimateBase"/> yang tepat untuk seluruh 7 Hero (0..6).
    /// </summary>
    public static class HeroUltimateFactory
    {
        public static HeroUltimateBase CreateForHero(int heroIndex)
        {
            switch (heroIndex)
            {
                case 0: return new AlekkCrimsonAxeUltimate();
                case 1: return new ErikaKatanaBlitzUltimate();
                case 2: return new RexBreachShockwaveUltimate();
                case 3: return new VexBioPurgeUltimate();
                case 4: return new LunaOrbitalRailgunUltimate();
                case 5: return new NovaNapalmAirstrikeUltimate();
                case 6: return new HankIronJuggernautUltimate();
                default: return new AlekkCrimsonAxeUltimate();
            }
        }
    }
}
