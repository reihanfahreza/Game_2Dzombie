using Outbreak.Core;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Composition — Materi Minggu 9 &amp; 10 TP304]
    /// Layanan khusus Event Shop yang menukar Event Token dengan 6 hadiah eksklusif
    /// (<see cref="EventShopCatalog"/>) melalui <see cref="PlayerInventory"/>.
    /// </summary>
    public sealed class EventShopService
    {
        private readonly PlayerInventory _inventory;

        public EventShopService(PlayerInventory inventory)
        {
            _inventory = inventory;
        }

        public bool CanAfford(int offerIndex)
        {
            if (_inventory == null) return false;
            EventShopOffer offer = EventShopCatalog.Get(offerIndex);
            return _inventory.EventTokens >= offer.TokenCost;
        }

        /// <summary>
        /// Mencoba menukar Event Token dengan hadiah pada indeks 0..5.
        /// Mengembalikan pesan hadiah yang bisa ditampilkan langsung pada Toast UI.
        /// </summary>
        public bool TryPurchase(int offerIndex, out string rewardMessage)
        {
            rewardMessage = string.Empty;
            if (_inventory == null) return false;

            EventShopOffer offer = EventShopCatalog.Get(offerIndex);
            if (!_inventory.TrySpendEventTokens(offer.TokenCost))
            {
                rewardMessage = $"Need {offer.TokenCost} Event Tokens!";
                return false;
            }

            switch (offer.Kind)
            {
                case EventOfferKind.CashDrop:
                    _inventory.AddCash(350);
                    rewardMessage = "+$350 Cash added!";
                    return true;

                case EventOfferKind.CombatSupplyCrate:
                    _inventory.AddMedkits(2);
                    _inventory.AddAmmoBoxes(2);
                    _inventory.AddRevives(1);
                    rewardMessage = "+2 Medkits, +2 Ammo Boxes, +1 Revive!";
                    return true;

                case EventOfferKind.HeroUpgradeCore:
                    int heroIdx = _inventory.SelectedHeroIndex;
                    if (_inventory.TryUpgradeHeroFree(heroIdx))
                    {
                        HeroProfile hp = HeroCatalog.Get(heroIdx);
                        rewardMessage = $"{hp.Name} upgraded FREE to LV.{_inventory.GetHeroLevel(heroIdx)}!";
                    }
                    else
                    {
                        _inventory.AddCash(650);
                        rewardMessage = "Hero already MAX LV.5! Converted to +$650 Cash!";
                    }
                    return true;

                case EventOfferKind.WarChestCash:
                    _inventory.AddCash(1000);
                    rewardMessage = "+$1.000 War Chest Cash added!";
                    return true;

                case EventOfferKind.HeroContractLuna:
                    if (!_inventory.IsHeroUnlocked(4))
                    {
                        _inventory.UnlockHero(4);
                        rewardMessage = "Hero LUNA + PHANTOM Sniper UNLOCKED!";
                    }
                    else
                    {
                        _inventory.AddCash(1600);
                        rewardMessage = "LUNA already owned! Converted to +$1.600 Cash!";
                    }
                    return true;

                case EventOfferKind.HeroContractNova:
                    if (!_inventory.IsHeroUnlocked(5))
                    {
                        _inventory.UnlockHero(5);
                        rewardMessage = "Hero NOVA + INFERNO Launcher UNLOCKED!";
                    }
                    else
                    {
                        _inventory.AddCash(2200);
                        rewardMessage = "NOVA already owned! Converted to +$2.200 Cash!";
                    }
                    return true;

                default:
                    return false;
            }
        }
    }
}
