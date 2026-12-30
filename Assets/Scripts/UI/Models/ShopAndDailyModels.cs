using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// Referensi dan data satu kartu barang dagangan pada layar Toko (08_ShopScreen).
    /// </summary>
    [Serializable]
    public class ShopCardUI
    {
        public int itemIndex;
        public string itemName;
        public string subtitle;
        public string descLine1;
        public string descLine2;
        public string effectText;
        public int unitPrice;
        public int rewardKind; // 0 = Medkit, 1 = Ammo, 2 = Revive
        public int rewardAmount;
        public Sprite artSprite;
        public GameObject selectedBorder;
        public GameObject notEnoughCashLabel;
        public Image glowImage;
        public Sprite yellowGlowSprite;
        public Sprite redGlowSprite;
        public Image priceButtonImage;
        public Sprite greenBtnSprite;
        public Sprite darkBtnSprite;
        public TextMeshProUGUI[] priceTexts;
    }

    /// <summary>
    /// Referensi dan data satu kartu hadiah harian (Hari 1..7) pada layar Daily Reward.
    /// </summary>
    [Serializable]
    public class DailyCardUI
    {
        public int dayNumber;
        public string amountLabel;
        public string subLabel;
        public int rewardKind; // 0 = Cash, 1 = Medkit, 2 = Ammo, 3 = MysteryGunChest
        public int rewardAmount;
        public Sprite artSprite;
        public Image headImage;
        public Sprite headClaimedSprite;
        public Sprite headTodaySprite;
        public Sprite headUpcomingSprite;
        public Sprite headBonusSprite;
        public TextMeshProUGUI[] dayTitleTexts;
        public TextMeshProUGUI[] amountTexts;
        public GameObject claimedOverlay;
        public GameObject todayBorder;
        public GameObject todayBadge;
    }
}
