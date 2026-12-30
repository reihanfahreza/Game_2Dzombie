using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Presenter Visual Energy Bar, Tombol [F] &amp; Cut-In Banner]
    /// Memisahkan seluruh logika tampilan UI Ultimate dari aturan gameplay inti di <see cref="HeroUltimateSystem"/>:
    /// 1) Bar ENERGY mulus di visor kiri atas (0..100, biru sian -> emas berkedip saat penuh)
    /// 2) Tombol oktagonal [F] kiri bawah (badge READY 100% berbingkai merah + cincin kilat berputar)
    /// 3) Persona 5 Comic Cut-In Banner non-blocking (0.72 detik) saat Ultimate diaktifkan
    /// </summary>
    public sealed class UltimateHudPresenter
    {
        public const float CutInDuration = 0.72f;

        private Image _hudEnergyBarFillImg;
        private TextMeshProUGUI _hudEnergyValueTxt;
        private Button _hudButton;
        private Image _hudIconImg;
        private Image _hudReadyRingImg;
        private Image _hudChargeFillImg;
        private Image _hudStatusBorderImg;
        private TextMeshProUGUI _hudStatusTxt;

        private RectTransform _cutInRoot;
        private Image _cutInBannerImg;
        private Image _cutInPortraitImg;
        private TextMeshProUGUI _cutInSubTxt;
        private TextMeshProUGUI _cutInTitleTxt;
        private CanvasGroup _cutInGroup;

        private float _cutInTimer;
        private float _ringSpinAngle;

        public void BindHud(
            Button ultButton,
            Image iconImg,
            Image readyRingImg,
            Image chargeFillImg,
            TextMeshProUGUI statusTxt,
            RectTransform cutInRoot,
            Image cutInBannerImg,
            Image cutInPortraitImg,
            TextMeshProUGUI cutInSubTxt,
            TextMeshProUGUI cutInTitleTxt,
            Image energyBarFillImg = null,
            TextMeshProUGUI energyValueTxt = null,
            Image statusBorderImg = null)
        {
            _hudEnergyBarFillImg = energyBarFillImg;
            _hudEnergyValueTxt = energyValueTxt;
            _hudButton = ultButton;
            _hudIconImg = iconImg;
            _hudReadyRingImg = readyRingImg;
            _hudChargeFillImg = chargeFillImg;
            _hudStatusBorderImg = statusBorderImg;
            _hudStatusTxt = statusTxt;

            _cutInRoot = cutInRoot;
            _cutInBannerImg = cutInBannerImg;
            _cutInPortraitImg = cutInPortraitImg;
            _cutInSubTxt = cutInSubTxt;
            _cutInTitleTxt = cutInTitleTxt;
            if (_cutInRoot != null)
            {
                _cutInGroup = _cutInRoot.GetComponent<CanvasGroup>() ?? _cutInRoot.gameObject.AddComponent<CanvasGroup>();
                _cutInRoot.gameObject.SetActive(false);
            }
        }

        public void SetHeroButtonIcon(Sprite icon)
        {
            if (_hudIconImg == null) return;
            if (icon != null) _hudIconImg.sprite = icon;
            _hudIconImg.preserveAspect = true;
        }

        public void ShowCutInBanner(int heroIndex, IHeroUltimate ultimate, UltimateVisualBank visuals)
        {
            if (_cutInRoot == null || ultimate == null) return;
            _cutInTimer = CutInDuration;
            _cutInRoot.gameObject.SetActive(true);
            _cutInRoot.SetAsLastSibling();

            if (_cutInBannerImg != null && visuals.CutInBanner != null) _cutInBannerImg.sprite = visuals.CutInBanner;
            if (_cutInPortraitImg != null)
            {
                Sprite pose = visuals.GetHeroPose(heroIndex);
                if (pose != null) _cutInPortraitImg.sprite = pose;
                _cutInPortraitImg.preserveAspect = true;
            }

            HeroProfile hp = HeroCatalog.Get(heroIndex);
            if (_cutInSubTxt != null)
            {
                _cutInSubTxt.text = $"{hp.Name} // ULTIMATE ACTIVATED!";
                _cutInSubTxt.color = ultimate.ThemeColor;
            }
            if (_cutInTitleTxt != null) _cutInTitleTxt.text = $"{ultimate.UltimateName}!";
            TickCutIn(0f);
        }

        public void HideCutIn()
        {
            _cutInTimer = 0f;
            if (_cutInRoot != null) _cutInRoot.gameObject.SetActive(false);
        }

        public void TickCutIn(float dt)
        {
            if (_cutInRoot == null || !_cutInRoot.gameObject.activeSelf) return;
            _cutInTimer -= dt;
            float elapsed = CutInDuration - Mathf.Max(0f, _cutInTimer);
            float slideX = 0f;
            float alpha = 1f;
            if (elapsed < 0.18f)
            {
                slideX = (1f - OutbreakEase.OutBack(elapsed / 0.18f)) * -520f;
            }
            else if (elapsed > CutInDuration - 0.20f)
            {
                float o = Mathf.Clamp01((elapsed - (CutInDuration - 0.20f)) / 0.20f);
                slideX = o * 520f;
                alpha = 1f - o;
            }

            _cutInRoot.anchoredPosition = new Vector2(960f + slideX, -310f);
            if (_cutInGroup != null) _cutInGroup.alpha = alpha;

            if (_cutInTimer <= 0f)
            {
                _cutInRoot.gameObject.SetActive(false);
            }
        }

        public void RefreshHud(float dt, float charge, float chargeRatio, bool isReady, bool isActive, IHeroUltimate ultimate)
        {
            float ratio = isActive ? 1f : chargeRatio;
            int pct = Mathf.FloorToInt(charge);

            // 1) Top-Left Operator Visor Smooth ENERGY Bar
            if (_hudEnergyBarFillImg != null)
            {
                _hudEnergyBarFillImg.fillAmount = ratio;
                if (isActive)
                {
                    _hudEnergyBarFillImg.color = ultimate != null ? ultimate.ThemeColor : new Color(1f, 0.84f, 0.20f, 1f);
                }
                else if (isReady)
                {
                    float pulse = 0.88f + 0.12f * Mathf.Sin(Time.unscaledTime * 7f);
                    _hudEnergyBarFillImg.color = new Color(1f * pulse, 0.82f * pulse, 0.16f, 1f);
                }
                else
                {
                    _hudEnergyBarFillImg.color = new Color(0.14f, 0.78f, 1.00f, 1f);
                }
            }
            if (_hudEnergyValueTxt != null)
            {
                if (isActive)
                {
                    _hudEnergyValueTxt.text = "ACTIVE!";
                    _hudEnergyValueTxt.color = new Color(1f, 0.92f, 0.45f, 1f);
                }
                else if (isReady)
                {
                    _hudEnergyValueTxt.text = "100 / 100  •  [F] READY!";
                    _hudEnergyValueTxt.color = new Color(1f, 0.94f, 0.48f, 1f);
                }
                else
                {
                    _hudEnergyValueTxt.text = $"{pct} / 100";
                    _hudEnergyValueTxt.color = Color.white;
                }
            }

            // 2) Bottom-Left Octagonal [F] Ultimate Button
            if (_hudChargeFillImg != null)
            {
                _hudChargeFillImg.fillAmount = ratio;
                if (isReady || isActive)
                {
                    Color tc = ultimate != null ? ultimate.ThemeColor : new Color(1f, 0.34f, 0.20f, 1f);
                    _hudChargeFillImg.color = new Color(tc.r, tc.g, tc.b, 0.18f);
                }
                else
                {
                    _hudChargeFillImg.color = new Color(0.14f, 0.78f, 1.00f, 0.36f);
                }
            }
            if (_hudIconImg != null)
            {
                _hudIconImg.color = (isReady || isActive)
                    ? Color.white
                    : new Color(0.75f, 0.80f, 0.88f, 0.62f);
            }
            if (_hudReadyRingImg != null)
            {
                bool showRing = isReady || isActive;
                if (_hudReadyRingImg.gameObject.activeSelf != showRing) _hudReadyRingImg.gameObject.SetActive(showRing);
                if (showRing)
                {
                    _ringSpinAngle -= dt * 48f;
                    _hudReadyRingImg.rectTransform.localEulerAngles = new Vector3(0f, 0f, _ringSpinAngle);
                }
            }
            if (_hudStatusTxt != null)
            {
                if (isActive)
                {
                    _hudStatusTxt.text = "ACTIVE!";
                    _hudStatusTxt.color = ultimate != null ? ultimate.ThemeColor : new Color(1f, 0.86f, 0.22f, 1f);
                }
                else if (isReady)
                {
                    _hudStatusTxt.text = "READY 100%";
                    _hudStatusTxt.color = new Color(1f, 0.30f, 0.24f, 1f);
                }
                else
                {
                    _hudStatusTxt.text = $"ENERGY {pct}%";
                    _hudStatusTxt.color = new Color(0.32f, 0.86f, 1.00f, 1f);
                }
            }
            if (_hudStatusBorderImg != null)
            {
                if (isActive)
                    _hudStatusBorderImg.color = ultimate != null ? ultimate.ThemeColor : new Color(1f, 0.84f, 0.20f, 1f);
                else if (isReady)
                    _hudStatusBorderImg.color = new Color(0.95f, 0.22f, 0.18f, 1f);
                else
                    _hudStatusBorderImg.color = new Color(0.18f, 0.52f, 0.68f, 0.92f);
            }
            if (_hudButton != null)
            {
                _hudButton.interactable = isReady;
            }
        }
    }
}
