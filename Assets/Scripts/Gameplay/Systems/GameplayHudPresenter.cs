using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Pemisahan Tampilan HUD dari Logika Gameplay]
    /// Bertanggung jawab memperbarui seluruh elemen visual Gameplay HUD:
    /// bar HP &amp; angka darah, nama/ikon senjata, jumlah peluru &amp; status reload,
    /// stok Medkit &amp; Ammo Box, progress objektif, peringatan Low HP / Out of Ammo, serta Boss HP Bar.
    /// </summary>
    public sealed class GameplayHudPresenter
    {
        private const float LowHpRatioThreshold = 0.25f;
        private const float DefaultToastY = 240f;
        private const float BossToastY = 326f;

        private Image _hpFillImage;
        private TextMeshProUGUI[] _hpValueTexts;
        private TextMeshProUGUI[] _weaponNameTexts;
        private TextMeshProUGUI[] _ammoCountTexts;
        private TextMeshProUGUI _ammoLabelText;
        private TextMeshProUGUI[] _medkitCountTexts;
        private TextMeshProUGUI[] _ammoBoxCountTexts;
        private Image _objProgressFillImage;
        private Image _hudWeaponImage;
        private Image _hudHeroPortraitImage;
        private Sprite[] _hudHeroPortraits;
        private TextMeshProUGUI _hudHeroNameText;
        private TextMeshProUGUI _hudHeroLevelText;
        private TextMeshProUGUI _hudWaveValueText;
        private TextMeshProUGUI _hudAmmoMaxText;
        private TextMeshProUGUI _hudRunCashText;

        private Image _lowHpVignette;
        private GameObject _lowHpChip;
        private GameObject _ammoBoxHighlight;
        private GameObject _bossBarRoot;
        private Image _bossBarFill;
        private TextMeshProUGUI[] _bossBarPercentTexts;

        private bool _lowHpWarned;
        private bool _ammoWarningShown;

        /// <summary>Menghubungkan seluruh komponen UI HUD dari scene Unity ke presenter ini.</summary>
        public void BindReferences(
            Image hpFill,
            TextMeshProUGUI[] hpTexts,
            TextMeshProUGUI[] weaponNameTexts,
            TextMeshProUGUI[] ammoCountTexts,
            TextMeshProUGUI ammoLabelText,
            TextMeshProUGUI[] medkitCountTexts,
            TextMeshProUGUI[] ammoBoxCountTexts,
            Image objProgressFill,
            Image hudWeaponImg,
            Image hudHeroPortraitImg,
            Sprite[] hudHeroPortraits,
            TextMeshProUGUI hudHeroNameTxt,
            TextMeshProUGUI hudHeroLevelTxt,
            TextMeshProUGUI hudWaveValueTxt,
            TextMeshProUGUI hudAmmoMaxTxt,
            TextMeshProUGUI hudRunCashTxt,
            Image lowHpVignette,
            GameObject lowHpChip,
            GameObject ammoBoxHighlight,
            GameObject bossBarRoot,
            Image bossBarFill,
            TextMeshProUGUI[] bossBarPercentTexts)
        {
            _hpFillImage = hpFill;
            _hpValueTexts = hpTexts;
            _weaponNameTexts = weaponNameTexts;
            _ammoCountTexts = ammoCountTexts;
            _ammoLabelText = ammoLabelText;
            _medkitCountTexts = medkitCountTexts;
            _ammoBoxCountTexts = ammoBoxCountTexts;
            _objProgressFillImage = objProgressFill;
            _hudWeaponImage = hudWeaponImg;
            _hudHeroPortraitImage = hudHeroPortraitImg;
            _hudHeroPortraits = hudHeroPortraits;
            _hudHeroNameText = hudHeroNameTxt;
            _hudHeroLevelText = hudHeroLevelTxt;
            _hudWaveValueText = hudWaveValueTxt;
            _hudAmmoMaxText = hudAmmoMaxTxt;
            _hudRunCashText = hudRunCashTxt;
            _lowHpVignette = lowHpVignette;
            _lowHpChip = lowHpChip;
            _ammoBoxHighlight = ammoBoxHighlight;
            _bossBarRoot = bossBarRoot;
            _bossBarFill = bossBarFill;
            _bossBarPercentTexts = bossBarPercentTexts;
        }

        /// <summary>Mengatur ikon Hero, nama Hero, badge level upgrade, ikon/nama senjata, dan bar HUD saat misi dimulai.</summary>
        public void SetupRunHeader(int heroIndex, string heroName, int heroLevel, Sprite gunSprite, string gunName, int maxMag)
        {
            if (_hudWeaponImage != null && gunSprite != null)
            {
                _hudWeaponImage.sprite = gunSprite;
                _hudWeaponImage.preserveAspect = true;
            }
            SetTextArray(_weaponNameTexts, gunName);
            if (_hudHeroNameText != null) _hudHeroNameText.text = heroName;
            if (_hudHeroLevelText != null) _hudHeroLevelText.text = $"LV.{Mathf.Clamp(heroLevel, 1, 5)}";

            if (_hudHeroPortraitImage != null && _hudHeroPortraits != null
                && heroIndex >= 0 && heroIndex < _hudHeroPortraits.Length && _hudHeroPortraits[heroIndex] != null)
            {
                _hudHeroPortraitImage.sprite = _hudHeroPortraits[heroIndex];
                _hudHeroPortraitImage.preserveAspect = true;
            }

            if (_hudAmmoMaxText != null) _hudAmmoMaxText.text = $"/ {maxMag}";

            ConfigureHorizontalFill(_hpFillImage);
            ConfigureHorizontalFill(_objProgressFillImage);
            ResetAlertFlags();
        }

        public void ResetAlertFlags()
        {
            _lowHpWarned = false;
            _ammoWarningShown = false;
        }

        public void ResetAmmoWarning() => _ammoWarningShown = false;

        /// <summary>Memperbarui semua angka dan bar pada Gameplay HUD setiap frame.</summary>
        public void RefreshHud(
            PlayerSurvivor player,
            PlayerWeaponController weaponCtrl,
            MissionSessionManager mission,
            CombatTrainingManager training,
            int ownedMedkits,
            int ownedAmmoBoxes,
            bool bossSpawned,
            Action<string> onPushTrainingHud,
            Action<string, int> onPushMissionHud)
        {
            int hpInt = Mathf.CeilToInt(player.CurrentHp);
            int maxHpInt = Mathf.Max(1, player.MaxHp);
            SetTextArray(_hpValueTexts, _hudHeroPortraitImage != null ? $"{hpInt} / {maxHpInt}" : hpInt.ToString());
            if (_hpFillImage != null) _hpFillImage.fillAmount = player.HpRatio;

            if (_hudAmmoMaxText != null) _hudAmmoMaxText.text = $"/ {weaponCtrl.MaxMag}";
            if (_hudRunCashText != null) _hudRunCashText.text = $"+${mission.CurrentKills * 15}";

            int reserve = weaponCtrl.GetTotalReserveAmmo();
            int totalAmmoLeft = weaponCtrl.CurrentMag + reserve;
            SetTextArray(_ammoCountTexts, weaponCtrl.IsReloading ? ".." : weaponCtrl.CurrentMag.ToString());

            bool noAmmo = totalAmmoLeft <= 0 && !weaponCtrl.IsReloading;
            if (_ammoCountTexts != null)
            {
                Color ammoCol = noAmmo ? new Color(1f, 0.353f, 0.353f, 1f) : new Color(1f, 0.855f, 0.22f, 1f);
                foreach (var t in _ammoCountTexts)
                {
                    if (t != null && !t.name.EndsWith("_Shadow")) t.color = ammoCol;
                }
            }

            if (_ammoLabelText != null)
            {
                _ammoLabelText.color = noAmmo ? new Color(1f, 0.541f, 0.541f, 1f) : new Color(0.604f, 0.604f, 0.627f, 1f);
                if (player.IsInvulnerable)
                    _ammoLabelText.text = OutbreakLocalization.Tr("REVIVED!");
                else if (weaponCtrl.IsReloading)
                    _ammoLabelText.text = OutbreakLocalization.Tr("RELOADING");
                else if (totalAmmoLeft <= 0)
                    _ammoLabelText.text = OutbreakLocalization.Tr("NO AMMO!");
                else
                    _ammoLabelText.text = _hudHeroPortraitImage != null
                        ? (reserve > 0 ? $"+{reserve} RES" : string.Empty)
                        : (reserve > 0 ? $"AMMO (+{reserve})" : "AMMO");
            }

            bool isTraining = training.IsActive;
            SetTextArray(_medkitCountTexts, isTraining ? "9" : (mission.Rule.IsNoMedkitMode ? "X" : ownedMedkits.ToString()));
            SetTextArray(_ammoBoxCountTexts, isTraining ? "9" : ownedAmmoBoxes.ToString());

            float objProgress = isTraining ? training.OverallProgress : mission.CalculateObjectiveProgress(bossSpawned);
            if (_objProgressFillImage != null) _objProgressFillImage.fillAmount = objProgress;

            if (isTraining)
            {
                if (_hudWaveValueText != null) _hudWaveValueText.text = $"{Mathf.Clamp(training.CurrentStep + 1, 1, 4)} / 4";
                string stepStr = OutbreakLocalization.TrF("STEP {0} / 4", Mathf.Clamp(training.CurrentStep + 1, 1, 4));
                onPushTrainingHud?.Invoke(stepStr);
            }
            else
            {
                if (_hudWaveValueText != null) _hudWaveValueText.text = mission.FormatHudWaveText();
                onPushMissionHud?.Invoke(mission.FormatHudObjectiveText(bossSpawned), Mathf.CeilToInt(mission.TimeRemaining));
            }
        }

        /// <summary>Memperbarui indikator peringatan Low HP, Out of Ammo, dan Boss HP Bar.</summary>
        public void UpdateAlerts(
            PlayerSurvivor player,
            PlayerWeaponController weaponCtrl,
            ZombieSpawner spawner,
            bool noMedkitMode,
            int ownedMedkits,
            int ownedAmmoBoxes,
            Action<ToastKind, string, string, float> showToast)
        {
            bool lowHp = !player.IsDead && player.CurrentHp < player.MaxHp * LowHpRatioThreshold;
            if (_lowHpVignette != null)
            {
                if (_lowHpVignette.gameObject.activeSelf != lowHp) _lowHpVignette.gameObject.SetActive(lowHp);
                if (lowHp) _lowHpVignette.color = new Color(1f, 1f, 1f, 0.65f + 0.35f * Mathf.Sin(Time.time * 5f));
            }

            bool canHeal = !noMedkitMode && ownedMedkits > 0;
            if (_lowHpChip != null) _lowHpChip.SetActive(lowHp && canHeal);

            float toastY = spawner.IsBossAlive ? BossToastY : DefaultToastY;
            if (lowHp && !_lowHpWarned)
            {
                showToast?.Invoke(ToastKind.Danger, "LOW HP!",
                    OutbreakLocalization.Tr(canHeal ? "Press E to use a medkit." : "No medkits left!"), toastY);
            }
            _lowHpWarned = lowHp;

            bool outOfAmmo = weaponCtrl.IsCompletelyOutOfAmmo;
            if (_ammoBoxHighlight != null) _ammoBoxHighlight.SetActive(outOfAmmo && ownedAmmoBoxes > 0);
            if (outOfAmmo && !_ammoWarningShown)
            {
                _ammoWarningShown = true;
                showToast?.Invoke(ToastKind.Warning, "OUT OF AMMO!",
                    OutbreakLocalization.Tr(ownedAmmoBoxes > 0 ? "Press Q to open an AMMO BOX." : "Buy an AMMO BOX in the SHOP."), toastY);
            }

            bool bossAlive = spawner.IsBossAlive;
            if (_bossBarRoot != null && _bossBarRoot.activeSelf != bossAlive) _bossBarRoot.SetActive(bossAlive);
            if (bossAlive && spawner.ActiveBoss != null)
            {
                float ratio = spawner.ActiveBoss.HpRatio;
                if (_bossBarFill != null) _bossBarFill.fillAmount = ratio;
                SetTextArray(_bossBarPercentTexts, Mathf.CeilToInt(ratio * 100f) + "%");
            }
        }

        /// <summary>Menyembunyikan seluruh alert HUD saat keluar misi atau game berakhir.</summary>
        public void HideAlerts()
        {
            if (_lowHpVignette != null) _lowHpVignette.gameObject.SetActive(false);
            if (_lowHpChip != null) _lowHpChip.SetActive(false);
            if (_ammoBoxHighlight != null) _ammoBoxHighlight.SetActive(false);
            if (_bossBarRoot != null) _bossBarRoot.SetActive(false);
        }

        /// <summary>Menentukan posisi Y toast agar tidak menimpa Boss HP Bar saat Boss muncul.</summary>
        public float GetToastY(bool isBossAlive) => isBossAlive ? BossToastY : DefaultToastY;

        private static void ConfigureHorizontalFill(Image img)
        {
            if (img == null) return;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        private static void SetTextArray(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null) arr[i].text = val;
            }
        }
    }
}
