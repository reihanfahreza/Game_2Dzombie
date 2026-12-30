using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Layar Deploy / Loading Misi]
    /// Menampilkan layar pemindaian satelit (radar zona, target misi, loadout Hero + Senjata, dan progress bar 40 segmen)
    /// sebelum transisi masuk ke arena tempur 11_GameplayHUD.
    /// </summary>
    public class OutbreakMissionLoadingScreen : MonoBehaviour
    {
        private const float BarStartX = 360f;
        private const float BarTravel = 1312f;
        private const float BarSpriteWidth = 1364f;
        private const float BarFillStart = 26f; // left edge of the first segment inside the bar sprite

        [Header("Per Mission (index = mission - 1)")]
        [SerializeField] private Sprite[] mapSprites;
        [SerializeField] private Sprite[] badgeSprites;
        [SerializeField] private Sprite[] zonePlateSprites;
        [SerializeField] private Sprite[] stampSprites;

        [Header("Target Zone")]
        [SerializeField] private Image mapImage;
        [SerializeField] private Image badgeImage;
        [SerializeField] private Image zonePlateImage;
        [SerializeField] private RectTransform reticle;
        [SerializeField] private RectTransform[] blips;
        [SerializeField] private float reticleSpeed = 20f;

        [Header("Mission Info")]
        [SerializeField] private TextMeshProUGUI targetLockedText;
        [SerializeField] private TextMeshProUGUI[] missionLabelTexts;
        [SerializeField] private TextMeshProUGUI[] missionNumberTexts;
        [SerializeField] private Image stampImage;
        [SerializeField] private TextMeshProUGUI[] objectiveTexts;
        [SerializeField] private TextMeshProUGUI[] timeTexts;
        [SerializeField] private TextMeshProUGUI[] rewardTexts;
        [SerializeField] private Image gunImage;
        [SerializeField] private TextMeshProUGUI[] gunNameTexts;
        [SerializeField] private OutbreakButton heroTag;

        [Header("Deploy Bar")]
        [SerializeField] private Image barFill;
        [SerializeField] private Image[] barSegments;
        [SerializeField] private Sprite segmentFilledSprite;
        [SerializeField] private Sprite segmentHeadSprite;
        [SerializeField] private RectTransform runner;
        [SerializeField] private RectTransform runnerShadow;
        [SerializeField] private TextMeshProUGUI[] deployingTexts;
        [SerializeField] private TextMeshProUGUI[] dotsTexts;
        [SerializeField] private TextMeshProUGUI[] percentTexts;
        [SerializeField] private float duration = 3f;

        [Header("Animated Runner Frames (6-frame r4 run cycle per hero — 7 Heroes)")]
        [SerializeField] private Sprite[] alekkRunFrames;
        [SerializeField] private Sprite[] erikaRunFrames;
        [SerializeField] private Sprite[] rexRunFrames;
        [SerializeField] private Sprite[] vexRunFrames;
        [SerializeField] private Sprite[] lunaRunFrames;
        [SerializeField] private Sprite[] novaRunFrames;
        [SerializeField] private Sprite[] hankRunFrames;
        [SerializeField] private float runFps = 13f;

        [Header("Tip")]
        [SerializeField] private Image tipKeycap;
        [SerializeField] private TextMeshProUGUI tipText;
        [SerializeField] private Sprite keycapQ;
        [SerializeField] private Sprite keycapE;

        private float _t;
        private float _animTime;
        private bool _finished;
        private float[] _blipPhases;
        private float _runnerBaseY;
        private float _shadowBaseY;
        private bool _capturedY;
        private Image _runnerImage;

        public void SetupMissionArt(Sprite[] maps, Sprite[] badges, Sprite[] plates, Sprite[] stamps)
        {
            mapSprites = maps;
            badgeSprites = badges;
            zonePlateSprites = plates;
            stampSprites = stamps;
        }

        public void SetupTargetZone(Image map, Image badge, Image plate, RectTransform reticleRt, RectTransform[] blipRts)
        {
            mapImage = map;
            badgeImage = badge;
            zonePlateImage = plate;
            reticle = reticleRt;
            blips = blipRts;
        }

        public void SetupInfo(TextMeshProUGUI lockedTxt, TextMeshProUGUI[] labelTxts, TextMeshProUGUI[] numberTxts, Image stamp,
            TextMeshProUGUI[] objTxts, TextMeshProUGUI[] timeTxts, TextMeshProUGUI[] rewTxts, Image gun, TextMeshProUGUI[] gunTxts, OutbreakButton heroTagBtn)
        {
            heroTag = heroTagBtn;
            targetLockedText = lockedTxt;
            missionLabelTexts = labelTxts;
            missionNumberTexts = numberTxts;
            stampImage = stamp;
            objectiveTexts = objTxts;
            timeTexts = timeTxts;
            rewardTexts = rewTxts;
            gunImage = gun;
            gunNameTexts = gunTxts;
        }

        public void SetupBar(Image fill, RectTransform runnerRt, RectTransform shadowRt, TextMeshProUGUI[] deployTxts, TextMeshProUGUI[] dots, TextMeshProUGUI[] percents)
        {
            barFill = fill;
            runner = runnerRt;
            runnerShadow = shadowRt;
            deployingTexts = deployTxts;
            dotsTexts = dots;
            percentTexts = percents;
        }

        public void SetupSegments(Image[] segments, Sprite filled, Sprite head)
        {
            barSegments = segments;
            segmentFilledSprite = filled;
            segmentHeadSprite = head;
        }

        public void SetupTip(Image keycap, TextMeshProUGUI tip, Sprite q, Sprite e)
        {
            tipKeycap = keycap;
            tipText = tip;
            keycapQ = q;
            keycapE = e;
        }

        public void SetupRunFrames(Sprite[] alekk, Sprite[] erika, Sprite[] hank)
        {
            alekkRunFrames = alekk;
            erikaRunFrames = erika;
            hankRunFrames = hank;
        }

        public void SetupAllHeroRunFrames(
            Sprite[] alekk, Sprite[] erika, Sprite[] rex, Sprite[] vex, Sprite[] luna, Sprite[] nova, Sprite[] hank)
        {
            alekkRunFrames = alekk;
            erikaRunFrames = erika;
            rexRunFrames = rex;
            vexRunFrames = vex;
            lunaRunFrames = luna;
            novaRunFrames = nova;
            hankRunFrames = hank;
        }

        private Sprite[] ActiveRunFrames()
        {
            int hero = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.SelectedHeroIndex : 0;
            switch (hero)
            {
                case 1: if (erikaRunFrames != null && erikaRunFrames.Length > 0) return erikaRunFrames; break;
                case 2: if (rexRunFrames != null && rexRunFrames.Length > 0) return rexRunFrames; break;
                case 3: if (vexRunFrames != null && vexRunFrames.Length > 0) return vexRunFrames; break;
                case 4: if (lunaRunFrames != null && lunaRunFrames.Length > 0) return lunaRunFrames; break;
                case 5: if (novaRunFrames != null && novaRunFrames.Length > 0) return novaRunFrames; break;
                case 6: if (hankRunFrames != null && hankRunFrames.Length > 0) return hankRunFrames; break;
            }
            return alekkRunFrames;
        }

        private void Capture()
        {
            if (_capturedY) return;
            if (runner != null)
            {
                _runnerBaseY = runner.anchoredPosition.y;
                _runnerImage = runner.GetComponent<Image>();
            }
            if (runnerShadow != null) _shadowBaseY = runnerShadow.anchoredPosition.y;
            _capturedY = true;
        }

        private void OnEnable()
        {
            Capture();
            _t = 0f;
            _animTime = 0f;
            _finished = false;
            BindMission();
            ScatterBlips();
            SetProgress(0f);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _t += dt;
            _animTime += dt;
            float p = Mathf.Clamp01(_t / Mathf.Max(0.01f, duration));
            SetProgress(p);

            if (reticle != null) reticle.Rotate(0f, 0f, reticleSpeed * Time.unscaledDeltaTime);
            PulseBlips();

            if (p >= 1f && !_finished && OutbreakUIManager.Instance != null)
            {
                _finished = true;
                OutbreakUIManager.Instance.BeginSelectedMission();
            }
        }

        private void BindMission()
        {
            OutbreakUIManager mgr = OutbreakUIManager.Instance;
            MissionPinUI mission = mgr != null ? mgr.SelectedMissionData : null;
            if (mission == null) return;

            int n = mission.missionNumber;
            SetSprite(mapImage, mapSprites, n);
            SetSprite(badgeImage, badgeSprites, n);
            SetSprite(zonePlateImage, zonePlateSprites, n);
            SetSprite(stampImage, stampSprites, n);
            if (stampImage != null && stampImage.sprite != null)
            {
                stampImage.rectTransform.sizeDelta = stampImage.sprite.rect.size;
            }

            if (targetLockedText != null) targetLockedText.text = TrF("TARGET LOCKED  •  ZONE {0:00}", n);
            SetTexts(missionLabelTexts, Tr("MISSION"));
            SetTexts(missionNumberTexts, n.ToString());
            PlaceAfter(missionLabelTexts, missionNumberTexts, 20f);

            SetTexts(objectiveTexts, Tr(mission.objectiveText));
            SetTexts(timeTexts, TrF("{0} SEC", mission.timeSeconds));
            SetTexts(rewardTexts, $"+{mgr.SelectedMissionReward}");

            if (gunImage != null) OutbreakUIManager.FitArt(gunImage, mgr.EquippedGunSprite, 305f, 100f);
            SetTexts(gunNameTexts, mgr.EquippedGunName);
            // "HERO" is also the Indonesian for "HEROES", so the language pass turns this label into HEROES
            if (heroTag != null) heroTag.SetText("HERO");

            SetTexts(deployingTexts, Tr("DEPLOYING"));
            PlaceAfter(deployingTexts, dotsTexts, 6f);

            // Tips point at the two item keys the mission is about to rely on (mission 4 allows no medkits)
            bool ammoTip = n == 4 || Random.value < 0.5f;
            if (tipKeycap != null) tipKeycap.sprite = ammoTip ? keycapQ : keycapE;
            if (tipText != null) tipText.text = Tr(ammoTip ? "Out of ammo? Press Q to open an AMMO BOX." : "Low on HP? Press E to use a MEDKIT.");
        }

        public void SetProgress(float p)
        {
            Capture();
            if (barSegments != null && barSegments.Length > 0)
            {
                if (barFill != null && barFill.gameObject.activeSelf) barFill.gameObject.SetActive(false);
                int n = barSegments.Length;
                int k = Mathf.Clamp(Mathf.RoundToInt(p * n), 0, n);
                for (int i = 0; i < n; i++)
                {
                    Image seg = barSegments[i];
                    if (seg == null) continue;
                    bool on = i < k;
                    seg.enabled = on;
                    if (on)
                    {
                        Sprite sp = (i == k - 1 && segmentHeadSprite != null) ? segmentHeadSprite : segmentFilledSprite;
                        if (sp != null) seg.sprite = sp;
                    }
                }
            }
            else if (barFill != null)
            {
                barFill.fillAmount = (BarFillStart + p * BarTravel) / BarSpriteWidth;
            }

            float tipX = BarStartX + p * BarTravel;
            bool running = p > 0f && p < 1f;
            bool staticPreview = running && _animTime <= 0.0001f;
            float frame = staticPreview ? 1.35f : _animTime * runFps;
            float bob = running ? Mathf.Abs(Mathf.Sin(frame * Mathf.PI / 3f)) * 6.5f : 0f;
            float tilt = running ? -4.5f + Mathf.Sin(frame * Mathf.PI / 1.5f) * 2.2f : 0f;

            if (runner != null)
            {
                runner.anchoredPosition = new Vector2(tipX - 6f, _runnerBaseY + bob);
                runner.localEulerAngles = new Vector3(0f, 0f, tilt);
                if (_runnerImage == null) _runnerImage = runner.GetComponent<Image>();
                Sprite[] frames = ActiveRunFrames();
                if (_runnerImage != null && frames != null && frames.Length > 0)
                {
                    int idx = staticPreview ? 1 % frames.Length : (running ? Mathf.FloorToInt(frame) % frames.Length : 0);
                    if (frames[idx] != null)
                    {
                        _runnerImage.sprite = frames[idx];
                        _runnerImage.preserveAspect = true;
                        runner.localScale = Vector3.one; // r4 frames natively face right!
                    }
                }
            }
            if (runnerShadow != null)
            {
                runnerShadow.anchoredPosition = new Vector2(tipX - 8f, _shadowBaseY);
                float shScale = 1f - bob * 0.03f;
                runnerShadow.localScale = new Vector3(shScale, 1f, 1f);
            }

            SetTexts(percentTexts, Mathf.RoundToInt(p * 100f) + "%");
        }

        // Zombie blips land somewhere new on every deploy, 120-330 px from the reticle centre
        private void ScatterBlips()
        {
            if (blips == null) return;
            _blipPhases = new float[blips.Length];
            Vector2 centre = reticle != null ? reticle.anchoredPosition : Vector2.zero;
            for (int i = 0; i < blips.Length; i++)
            {
                if (blips[i] == null) continue;
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float dist = Random.Range(120f, 330f);
                blips[i].anchoredPosition = centre + new Vector2(Mathf.Cos(angle) * dist * 1.15f, Mathf.Sin(angle) * dist * 0.85f);
                _blipPhases[i] = Random.Range(0f, Mathf.PI * 2f);
            }
        }

        private void PulseBlips()
        {
            if (blips == null || _blipPhases == null) return;
            for (int i = 0; i < blips.Length; i++)
            {
                if (blips[i] == null) continue;
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 4f + _blipPhases[i]);
                blips[i].localScale = Vector3.one * Mathf.Lerp(0.75f, 1.15f, wave);
            }
        }

        // Keeps a follow-up text right behind a label whose width depends on the language
        private static void PlaceAfter(TextMeshProUGUI[] labels, TextMeshProUGUI[] followers, float gap)
        {
            if (labels == null || followers == null || labels.Length == 0 || followers.Length == 0) return;
            TextMeshProUGUI main = labels[labels.Length - 1];
            if (main == null) return;
            float width = main.GetPreferredValues(main.text).x;
            for (int i = 0; i < followers.Length; i++)
            {
                if (followers[i] == null) continue;
                RectTransform rt = followers[i].rectTransform;
                float shadowOffset = followers[i].name.EndsWith("_Shadow") ? 3f : 0f;
                // Left-aligned texts sit in a box centred on anchoredPosition, so the box's left edge is half its width back
                rt.anchoredPosition = new Vector2(main.rectTransform.anchoredPosition.x - main.rectTransform.sizeDelta.x * 0.5f + width + gap + rt.sizeDelta.x * 0.5f + shadowOffset, rt.anchoredPosition.y);
            }
        }

        private static void SetSprite(Image img, Sprite[] sprites, int mission)
        {
            if (img == null || sprites == null || mission < 1 || mission > sprites.Length) return;
            if (sprites[mission - 1] != null) img.sprite = sprites[mission - 1];
        }

        private static void SetTexts(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            foreach (var t in arr)
            {
                if (t != null) t.text = val;
            }
        }
    }
}
