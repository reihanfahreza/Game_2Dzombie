using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>Daftar popup interaktif yang bisa dibuka dari Lobby Utama.</summary>
    public enum MenuV13Popup
    {
        None = 0,
        MissionSelect = 1,
        Daily = 2,
        Profile = 3,
        Guide = 4,
        Events = 5,
        Battlepass = 5
    }

    /// <summary>Daftar halaman di dalam popup Survival Guide.</summary>
    public enum GuideV13Page
    {
        Home = 0,
        HowToPlay = 1,
        Missions = 2,
        HeroesGrid = 3,
        GunsGrid = 4,
        Medkit = 5,
        AmmoBox = 6,
        HeroesDetail = 7,
        GunsDetail = 8,
        Zombies = 9,
        ZombieDetail = 10
    }

    /// <summary>Referensi satu baris misi di dalam popup Select Mission.</summary>
    [Serializable]
    public class MissionSelectRowV13
    {
        public int missionNumber;
        public Image borderImage;
        public Image accentBar;
        public Image mapThumbImage;
        public Image pinHexImage;
        public Image pinIconImage;
        public GameObject pinLockObj;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI diffText;
        public TextMeshProUGUI mapText;
        public GameObject starsGroup;
        public Image[] starImages;
        public GameObject nextTag;
        public GameObject lockIcon;
        public TextMeshProUGUI statusText;
    }

    /// <summary>Referensi satu kartu hadiah harian (Hari 1..7) pada popup Daily Reward.</summary>
    [Serializable]
    public class DailyCardV13
    {
        public int dayNumber;
        public Image borderImage;
        public Image tintImage;
        public GameObject dimOverlay;
        public TextMeshProUGUI dayTitleText;
        public GameObject lockIcon;
        public GameObject todayTag;
        public GameObject bonusTag;
        public Image artImage;
        public TextMeshProUGUI amountText;
        public TextMeshProUGUI subText;
        public GameObject claimedPill;
        public GameObject tomorrowPill;
        public GameObject claimButtonObj;
    }

    /// <summary>Referensi satu slot koleksi Hero/Senjata pada popup Profile.</summary>
    [Serializable]
    public class CollectionSlotV13
    {
        public Image borderImage;
        public Image artImage;
        public GameObject lockIcon;
        public TextMeshProUGUI nameText;
        public GameObject checkBadge;
        public GameObject equippedTag;
        public GameObject equipButtonObj;
        public GameObject priceChip;
        public TextMeshProUGUI priceText;
    }

    /// <summary>Referensi satu pilihan background profil pada popup Background Picker.</summary>
    [Serializable]
    public class BgOptionV13
    {
        public Image borderImage;
        public GameObject selectedTag;
        public GameObject lockedOverlay;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI needText;
        public Image needStarIcon;
    }

    /// <summary>Referensi satu kartu anggota tim RRBY pada tab Profile → About.</summary>
    [Serializable]
    public class MemberCardV13
    {
        public Image borderImage;
        public GameObject pointerTriangle;
    }

    /// <summary>Referensi satu kartu grid Hero/Senjata pada Survival Guide.</summary>
    [Serializable]
    public class GuideGridCardV13
    {
        public GameObject root;
        public Image frameImage;
        public Image artImage;
        public GameObject lockIcon;
        public TextMeshProUGUI nameText;
        public GameObject checkBadge;
        public GameObject priceChip;
        public TextMeshProUGUI priceText;
    }

    /// <summary>Referensi satu baris bar segmen stat pada halaman detail Survival Guide.</summary>
    [Serializable]
    public class GuideStatRowV13
    {
        public Image[] segments;
        public TextMeshProUGUI valueText;
    }
}
