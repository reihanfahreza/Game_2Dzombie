using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// Referensi UI satu baris slot pada layar pemilihan Hero (03_HeroesScreen) dan Senjata (04_GunsScreen).
    /// </summary>
    [Serializable]
    public class ItemSlotUI
    {
        public GameObject lockedVisuals;
        public GameObject unlockedVisuals;
        public Image strip;
        public GameObject check;
        public GameObject focusBorder;
        public TextMeshProUGUI[] priceTexts;
    }

    /// <summary>
    /// Referensi tata letak bersama untuk layar Heroes dan Guns (preview, stat bar, tombol aksi, dan daftar slot).
    /// </summary>
    [Serializable]
    public class ItemScreenUI
    {
        public TextMeshProUGUI[] nameTexts;
        public OutbreakButton tagBadge;
        public GameObject lockedTag;
        public Image namePlate;
        public Image previewArt;
        public GameObject previewLock;
        public TextMeshProUGUI[] statValues;
        public Image[] statFills;
        public TextMeshProUGUI hintText;
        public OutbreakButton actionButton;
        public GameObject actionCheck;
        public GameObject unlockContent;
        public TextMeshProUGUI[] unlockPriceTexts;
        public ItemSlotUI[] slots;
    }
}
