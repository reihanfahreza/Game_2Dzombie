using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// Referensi dan metadata satu pin misi (Misi 1..5) di peta Main Menu.
    /// </summary>
    [Serializable]
    public class MissionPinUI
    {
        public int missionNumber;
        public string difficulty;
        public Sprite badgeSprite;
        public string objectiveText;
        public string conditionText;
        public string hudProgressText;
        public string winProgressText;
        public string loseProgressText;
        public int timeSeconds;
        public int rewardCash;
        public GameObject playGlow;
        public GameObject lockOverlay;
        public Image hexImage;
        public Sprite hexSprite;
        public Sprite hexLockedSprite;
        public Image weaponImage;
        public GameObject clearedCheck;
        public GameObject starsGroup;
        public Image starsImage;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI difficultyText;
        public Color difficultyColor;
    }

    /// <summary>
    /// Referensi satu kartu pada carousel pemilihan misi di Main Menu.
    /// </summary>
    [Serializable]
    public class MissionCarouselCardUI
    {
        public int missionNumber;
        public RectTransform root;
        public GameObject selectedFrame;
        public Image mapImage;
        public Image badgeImage;
        public Image diffTagImage;
        public Sprite diffSprite;
        public Sprite diffLockedSprite;
        public TextMeshProUGUI[] titleTexts;
        public TextMeshProUGUI diffText;
        public TextMeshProUGUI zoneText;
        public GameObject lockedGroup;
        public TextMeshProUGUI lockedReqText;
        public GameObject unlockedGroup;
        public TextMeshProUGUI objLabelText;
        public TextMeshProUGUI objValueText;
        public TextMeshProUGUI rewardValueText;
        public GameObject clearedStamp;
        public GameObject starsGroup;
        public Image[] starImages;
        public TextMeshProUGUI timeLimitText;
        public GameObject nextTag;
        public GameObject replayTag;
    }

    /// <summary>
    /// Referensi lengkap tampilan carousel misi &amp; bar loadout bawah pada Main Menu.
    /// </summary>
    [Serializable]
    public class MainMenuV9UI
    {
        public GameObject carouselView;
        public GameObject mapView;
        public TextMeshProUGUI[] headerTitleTexts;
        public TextMeshProUGUI headerProgressText;
        public MissionCarouselCardUI[] cards;
        public RectTransform allClearedCard;
        public TextMeshProUGUI allClearedStarsText;
        public Button prevButton;
        public Button nextButton;
        public Image prevButtonImage;
        public Image nextButtonImage;
        public Sprite arrowLeftSprite;
        public Sprite arrowRightSprite;
        public Sprite arrowDisabledSprite;
        public Sprite starFilledSprite;
        public Sprite starEmptySprite;

        public TextMeshProUGUI[] barHeroNameTexts;
        public Image[] barHeroHpSegs;
        public Image[] barHeroAtkSegs;
        public Image[] barHeroSpdSegs;
        public TextMeshProUGUI barHeroHpVal;
        public TextMeshProUGUI barHeroAtkVal;
        public TextMeshProUGUI barHeroSpdVal;
        public Sprite statSegOnSprite;
        public Sprite statSegOffSprite;

        public Image barGunArt;
        public TextMeshProUGUI[] barGunNameTexts;
        public TextMeshProUGUI barGunDmgVal;
        public TextMeshProUGUI barGunAmmoVal;

        public GameObject barDailyAlertBadge;

        public TextMeshProUGUI playTabMissionText;
        public Image playTabDiffBg;
        public TextMeshProUGUI playTabDiffText;
        public TextMeshProUGUI playTabStatusText;
        public Button playButton;
        public TextMeshProUGUI[] playButtonTexts;
        public GameObject playIconObj;
        public GameObject playChevronObj;
    }
}
