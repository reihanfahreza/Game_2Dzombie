using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>Jenis hadiah eksklusif yang bisa ditukar dengan Event Token di Event Shop.</summary>
    public enum EventOfferKind
    {
        CashDrop = 0,
        CombatSupplyCrate = 1,
        HeroUpgradeCore = 2,
        WarChestCash = 3,
        HeroContractLuna = 4,
        HeroContractNova = 5
    }

    /// <summary>
    /// [OOP: Encapsulation &amp; Immutable Data Model]
    /// Spesifikasi satu item hadiah eksklusif di OUTBREAK Event Shop.
    /// </summary>
    public sealed class EventShopOffer
    {
        public int Index { get; }
        public EventOfferKind Kind { get; }
        public string Title { get; }
        public string Subtitle { get; }
        public int TokenCost { get; }
        public string TagLabel { get; }
        public bool TagIsRed { get; }
        public Color TopAccentColor { get; }
        public string ArtSpritePath { get; }
        public bool ShowLevelBadge { get; }

        public EventShopOffer(
            int index, EventOfferKind kind, string title, string subtitle, int tokenCost,
            string tagLabel, bool tagIsRed, Color topAccentColor, string artSpritePath, bool showLevelBadge = false)
        {
            Index = index;
            Kind = kind;
            Title = title;
            Subtitle = subtitle;
            TokenCost = tokenCost;
            TagLabel = tagLabel;
            TagIsRed = tagIsRed;
            TopAccentColor = topAccentColor;
            ArtSpritePath = artSpritePath;
            ShowLevelBadge = showLevelBadge;
        }
    }

    /// <summary>
    /// [OOP: Single Source of Truth]
    /// Katalog terpusat berisi 6 hadiah eksklusif Event Shop OUTBREAK.
    /// </summary>
    public static class EventShopCatalog
    {
        public const int Count = 6;

        private static readonly EventShopOffer[] Offers =
        {
            new EventShopOffer(
                0, EventOfferKind.CashDrop,
                "TACTICAL CASH DROP", "+$350 CASH  •  Instant Fund", 1,
                "POPULAR", false, new Color(0.337f, 0.788f, 0.149f, 1f),
                "13_shop_komponen/png/artitem_cash_x2.png"),

            new EventShopOffer(
                1, EventOfferKind.CombatSupplyCrate,
                "COMBAT SUPPLY CRATE", "+2 MED  •  +2 AMMO  •  +1 REVIVE", 2,
                "BUNDLE", false, new Color(0.949f, 0.761f, 0f, 1f),
                "06_icons_ui/png/art_daily_supply_crate.png"),

            new EventShopOffer(
                2, EventOfferKind.HeroUpgradeCore,
                "HERO UPGRADE CORE", "+1 FREE LV UP  •  Selected Hero", 3,
                "HOT", true, new Color(0.851f, 0.137f, 0.137f, 1f),
                "06_icons_ui/png/icon_lobby_heroes_helmet.png", showLevelBadge: true),

            new EventShopOffer(
                3, EventOfferKind.WarChestCash,
                "WAR CHEST CASH", "+$1.000 CASH  •  Big Payout", 4,
                "BEST VALUE", true, new Color(0.949f, 0.761f, 0f, 1f),
                "06_icons_ui/png/art_daily_bonus_chest.png"),

            new EventShopOffer(
                4, EventOfferKind.HeroContractLuna,
                "CONTRACT: LUNA", "Unlock LUNA + PHANTOM Sniper", 8,
                "HERO", false, new Color(0.659f, 0.380f, 1f, 1f),
                "10_game_art_png/hero_cutout_luna.png"),

            new EventShopOffer(
                5, EventOfferKind.HeroContractNova,
                "CONTRACT: NOVA", "Unlock NOVA + INFERNO Launcher", 10,
                "GRAND PRIZE", true, new Color(0.949f, 0.549f, 0.094f, 1f),
                "10_game_art_png/hero_cutout_nova.png")
        };

        public static EventShopOffer Get(int index)
        {
            return Offers[Mathf.Clamp(index, 0, Offers.Length - 1)];
        }
    }
}
