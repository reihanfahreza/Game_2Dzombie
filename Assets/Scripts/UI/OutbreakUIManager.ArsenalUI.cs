using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> yang menangani layar 7 Hero + Sistem Upgrade LV 1–5 (03_HeroesScreen)
    /// serta layar Kodeks 7 Senjata Khas (04_GunsScreen) menggunakan data dari
    /// <see cref="HeroCatalog"/>, <see cref="WeaponCatalog"/>, dan <see cref="Outbreak.Systems.PlayerInventory"/>.
    ///
    /// Setiap senjata kini menyatu permanen dengan Hero pemiliknya: membuka &amp; memilih Hero otomatis
    /// memakai senjata khasnya, dan meng-upgrade Hero otomatis menaikkan HP, Damage, dan Kapasitas Magasin!
    /// </summary>
    public partial class OutbreakUIManager
    {
        // ==================== LAYAR SENJATA KHAS (7 SIGNATURE WEAPONS CODEX) ====================

        public void SelectGun0() => PreviewGun(0);
        public void SelectGun1() => PreviewGun(1);
        public void SelectGun2() => PreviewGun(2);
        public void SelectGun3() => PreviewGun(3);
        public void SelectGun4() => PreviewGun(4);
        public void SelectGun5() => PreviewGun(5);
        public void SelectGun6() => PreviewGun(6);

        public void OpenGunsPreview(int gun)
        {
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(Mathf.Clamp(gun, 0, WeaponCatalog.Count - 1));
            OpenHeroPreview(owner.Index);
        }

        private void PreviewGun(int gun)
        {
            _previewGunIndex = Mathf.Clamp(gun, 0, WeaponCatalog.Count - 1);
            PlayClickSFX();
            RefreshGunsUI();
        }

        public void EquipGunDirect(int gun)
        {
            gun = Mathf.Clamp(gun, 0, WeaponCatalog.Count - 1);
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gun);
            if (!_inventory.IsHeroUnlocked(owner.Index) || owner.Index == _inventory.SelectedHeroIndex) return;
            _inventory.TrySelectHero(owner.Index);
            if (_audioService.HasReloadClip) PlayReloadSFX();
            else PlayClickSFX();
            RefreshHeroDisplays();
            RefreshHeroesUI();
            RefreshGunsUI();
            if (menuV13 != null) menuV13.RefreshAll();
            if (tutorialOverlay != null) tutorialOverlay.RefreshLocalizedTexts();
        }

        /// <summary>
        /// Tombol aksi di layar GUNS: karena senjata menyatu dengan Hero,
        /// jika Hero pemiliknya sudah terbuka langsung memilih Hero tersebut; jika belum, langsung arahkan ke layar HEROES / Day 7!
        /// </summary>
        public void OnGunActionButton()
        {
            int gun = Mathf.Clamp(_previewGunIndex, 0, WeaponCatalog.Count - 1);
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gun);

            if (!_inventory.IsHeroUnlocked(owner.Index))
            {
                if (owner.IsDay7Exclusive) NavToDailyReward();
                else OpenHeroPreview(owner.Index);
                return;
            }
            if (owner.Index == _inventory.SelectedHeroIndex)
            {
                // Sudah aktif — langsung arahkan ke layar HEROES untuk upgrade level!
                OpenHeroPreview(owner.Index);
                return;
            }

            _inventory.TrySelectHero(owner.Index);
            if (_audioService.HasReloadClip) PlayReloadSFX();
            else PlayClickSFX();
            RefreshHeroDisplays();
            RefreshHeroesUI();
            RefreshGunsUI();
        }

        private void CompleteGunPurchase(int gun)
        {
            _pendingGunPurchase = -1;
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gun);
            CompleteHeroPurchase(owner.Index);
        }

        private void OpenUnlockSuccessPopup(int heroIndex)
        {
            HeroProfile info = HeroCatalog.Get(heroIndex);
            Sprite art = HeroArt(heroIndex) ?? GetGunSprite(info.SignatureWeaponIndex);
            FitArt(unlockSuccessArtImage, art, 240f, 165f);
            SetTextArray(unlockSuccessNameTexts, $"{info.Name} ({WeaponCatalog.Get(info.SignatureWeaponIndex).Name})");
            ShowModal(ModalType.UnlockSuccess);
        }

        public void UnlockPopupEquip()
        {
            _inventory.TrySelectHero(_previewHeroIndex);
            if (_audioService.HasReloadClip) PlayReloadSFX();
            else PlayClickSFX();
            RefreshHeroDisplays();
            RefreshHeroesUI();
            RefreshGunsUI();
            if (menuV13 != null) menuV13.RefreshAll();
            CloseModal();
        }

        public void RefreshGunsUI()
        {
            if (gunsUI == null || gunsUI.slots == null || gunsUI.slots.Length == 0) return;

            for (int i = 0; i < gunsUI.slots.Length; i++)
            {
                ItemSlotUI slot = gunsUI.slots[i];
                if (slot == null) continue;
                HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(i);
                bool owned = _inventory.IsHeroUnlocked(owner.Index);
                if (slot.lockedVisuals != null) slot.lockedVisuals.SetActive(!owned);
                if (slot.unlockedVisuals != null) slot.unlockedVisuals.SetActive(owned);
                if (owner.UnlockPrice > 0 && slot.priceTexts != null && slot.priceTexts.Length > 0)
                    SetTextArray(slot.priceTexts, FormatCash(owner.UnlockPrice));
            }

            int gun = Mathf.Clamp(_previewGunIndex, 0, WeaponCatalog.Count - 1);
            WeaponInfo info = WeaponCatalog.Get(gun);
            HeroProfile ownerHero = HeroCatalog.GetOwnerOfWeapon(gun);
            int ownerLevel = _inventory.GetHeroLevel(ownerHero.Index);

            int equipped = ActiveGunIndex;
            bool unlocked = _inventory.IsHeroUnlocked(ownerHero.Index);
            int scaledDmg = Mathf.RoundToInt(info.DamageDisplayValue * HeroUpgradeRules.GetAtkMultiplier(ownerLevel));
            int scaledMag = Mathf.RoundToInt(info.MagSize * HeroUpgradeRules.GetMagMultiplier(ownerLevel));
            string dmgLabel = info.Index == 2
                ? $"{Mathf.RoundToInt(16 * HeroUpgradeRules.GetAtkMultiplier(ownerLevel))}x7"
                : (info.Index == 6 ? $"{Mathf.RoundToInt(52 * HeroUpgradeRules.GetAtkMultiplier(ownerLevel))} AoE" : scaledDmg.ToString());

            SetTextArray(gunsUI.nameTexts, info.Name);
            if (gunsUI.tagBadge != null) gunsUI.tagBadge.SetText(TrF("GUN {0} / 7", gun + 1));
            if (gunsUI.lockedTag != null) gunsUI.lockedTag.SetActive(!unlocked);
            if (gunDossierNumText == null) SetNamePlate(gunsUI, unlocked);
            if (gunSprites != null && gun < gunSprites.Length) FitArt(gunsUI.previewArt, gunSprites[gun], 385f, 250f);

            if (gunPreviewCardAnimator != null) gunPreviewCardAnimator.SetTheme(ownerHero.Index, unlocked);
            if (gunDossierNumText != null) gunDossierNumText.text = $"#0{gun + 1}";
            if (gunDossierTypeText != null) gunDossierTypeText.text = $"{Tr("SIGNATURE")}  //  {ownerHero.Name} (LV.{ownerLevel})";
            if (gunCardSubtitleText != null) gunCardSubtitleText.text = Tr(info.Callsign);
            if (gunStatsHeaderSubText != null) gunStatsHeaderSubText.text = $"// {Tr(info.WeaponType)}";
            if (gunRoleDescText != null) gunRoleDescText.text = Tr(info.RoleDescription);
            if (gunPerkTitleText != null) gunPerkTitleText.text = Tr(info.PerkTitle);
            if (gunPerkDescText != null) gunPerkDescText.text = Tr(info.PerkDescription);
            if (gunBestHeroNameText != null) gunBestHeroNameText.text = $"{Tr("SIGNATURE:")} {ownerHero.Name}";
            if (gunBestHeroNoteText != null) gunBestHeroNoteText.text = Tr(info.BestHeroNote);
            if (gunBestHeroIcon != null && heroArtSprites != null && ownerHero.Index < heroArtSprites.Length && heroArtSprites[ownerHero.Index] != null)
            {
                gunBestHeroIcon.sprite = heroArtSprites[ownerHero.Index];
                gunBestHeroIcon.preserveAspect = true;
            }
            if (gunStatusHeaderText != null)
            {
                gunStatusHeaderText.text = !unlocked
                    ? TrF("UNLOCK WITH {0}", ownerHero.Name)
                    : (gun == equipped ? TrF("ACTIVE  •  {0} LV.{1}", ownerHero.Name, ownerLevel) : TrF("OWNED  •  {0} LV.{1}", ownerHero.Name, ownerLevel));
                gunStatusHeaderText.color = !unlocked ? new Color(1f, 0.55f, 0.45f, 1f) : (gun == equipped ? new Color(0.48f, 0.92f, 0.45f, 1f) : new Color(1f, 0.84f, 0.30f, 1f));
            }
            if (gunThemedAccents != null)
            {
                for (int i = 0; i < gunThemedAccents.Length; i++)
                    if (gunThemedAccents[i] != null) gunThemedAccents[i].color = info.ThemeColor;
            }

            SetStat(gunsUI, 0, dmgLabel, scaledDmg, WeaponCatalog.StatMaxValues[0]);
            SetStat(gunsUI, 1, scaledMag.ToString(), scaledMag, WeaponCatalog.StatMaxValues[1]);
            SetStat(gunsUI, 2, info.FireRateRpm.ToString(), info.FireRateRpm, WeaponCatalog.StatMaxValues[2]);

            for (int i = 0; i < gunsUI.slots.Length; i++)
                SetItemSlotState(gunsUI.slots[i], gun == i, equipped == i);

            string action = !unlocked
                ? (ownerHero.IsDay7Exclusive ? Tr("DAY 7 CHEST") : TrF("UNLOCK {0}", ownerHero.Name))
                : (gun == equipped ? TrF("UPGRADE {0}", ownerHero.Name) : TrF("USE {0}", ownerHero.Name));
            SetActionButton(gunsUI, action, false, false, true, true);

            if (gunsUI.hintText != null)
            {
                gunsUI.hintText.text = !unlocked
                    ? Tr(ownerHero.IsDay7Exclusive ? "Claim VEX on Day 7 Daily Chest!" : "Bound to its Hero — unlock & upgrade in HEROES.")
                    : TrF("Upgrading {0} boosts this weapon's DMG & Mag!", ownerHero.Name);
            }

            FitArt(mainMenuGunArt, EquippedGunSprite, 210f, 110f);
            RefreshMainMenuV9Loadout();
            if (menuV13 != null) menuV13.RefreshAll();
            if (tutorialOverlay != null) tutorialOverlay.RefreshLocalizedTexts();
        }

        // ==================== LAYAR 7 HERO & SISTEM UPGRADE LV 1–5 ====================

        public void SelectHero0() => PreviewHero(0);
        public void SelectHero1() => PreviewHero(1);
        public void SelectHero2() => PreviewHero(2);
        public void SelectHero3() => PreviewHero(3);
        public void SelectHero4() => PreviewHero(4);
        public void SelectHero5() => PreviewHero(5);
        public void SelectHero6() => PreviewHero(6);

        public void OpenHeroPreview(int hero)
        {
            PlayClickSFX();
            ShowScreen(ScreenType.Heroes);
            _previewHeroIndex = Mathf.Clamp(hero, 0, HeroCatalog.Count - 1);
            RefreshHeroesUI();
            ScrollHeroSlotIntoView(_previewHeroIndex);
        }

        public void OpenRecommendedGunForPreviewHero()
        {
            HeroProfile hero = HeroCatalog.Get(_previewHeroIndex);
            WeaponInfo sigGun = WeaponCatalog.Get(hero.SignatureWeaponIndex);
            int level = _inventory.GetHeroLevel(hero.Index);
            int curMag = Mathf.RoundToInt(sigGun.MagSize * HeroUpgradeRules.GetMagMultiplier(level));
            if (_audioService.HasReloadClip) PlayReloadSFX();
            else PlayClickSFX();
            ShowToast(ToastKind.Info, $"{sigGun.Name}  •  {Tr(sigGun.WeaponType)}", $"{Tr(sigGun.PerkTitle)} ({curMag} MAG · {sigGun.FireRateRpm} RPM)", MenuToastY);
        }

        public void ScrollHeroSlotIntoView(int heroIndex)
        {
            if (heroSlotsScrollRect == null || HeroCatalog.Count <= 1) return;
            float t = Mathf.Clamp01((float)heroIndex / (HeroCatalog.Count - 1));
            heroSlotsScrollRect.verticalNormalizedPosition = 1f - t;
        }

        public void SetHeroScrollNormalizedForTest(float normalizedTopToBottom)
        {
            if (heroSlotsScrollRect == null) return;
            heroSlotsScrollRect.verticalNormalizedPosition = Mathf.Clamp01(normalizedTopToBottom);
        }

        public void OpenRecommendedHeroForPreviewGun()
        {
            WeaponInfo gun = WeaponCatalog.Get(_previewGunIndex);
            PlayClickSFX();
            ShowScreen(ScreenType.Heroes);
            _previewHeroIndex = gun.RecommendedHeroIndex;
            RefreshHeroesUI();
        }

        private void PreviewHero(int hero)
        {
            _previewHeroIndex = Mathf.Clamp(hero, 0, HeroCatalog.Count - 1);
            PlayClickSFX();
            RefreshHeroesUI();
        }

        public void EquipHeroDirect(int hero)
        {
            hero = Mathf.Clamp(hero, 0, HeroCatalog.Count - 1);
            if (!_inventory.IsHeroUnlocked(hero) || hero == _inventory.SelectedHeroIndex) return;
            _inventory.TrySelectHero(hero);
            PlayClickSFX();
            RefreshHeroesUI();
            RefreshGunsUI();
            RefreshHeroDisplays();
            if (menuV13 != null) menuV13.RefreshAll();
            if (tutorialOverlay != null) tutorialOverlay.RefreshLocalizedTexts();
        }

        private Sprite HeroArt(int hero)
        {
            if (heroArtSprites != null && hero >= 0 && hero < heroArtSprites.Length && heroArtSprites[hero] != null)
                return heroArtSprites[hero];
            return hero == 0 ? heroSprite : null;
        }

        private bool IsHeroPlayable(int hero) => _inventory.IsHeroUnlocked(hero);

        /// <summary>
        /// Tombol utama kanan di layar HEROES:
        /// - Jika Hero terkunci (Day 7 -> ke Daily Reward; Berbayar -> buka popup beli Cash)
        /// - Jika Hero terbuka -> pilih Hero aktif (otomatis memakai senjata khasnya!)
        /// </summary>
        public void OnHeroActionButton()
        {
            int hero = Mathf.Clamp(_previewHeroIndex, 0, HeroCatalog.Count - 1);
            HeroProfile info = HeroCatalog.Get(hero);

            if (!_inventory.IsHeroUnlocked(hero))
            {
                if (info.IsDay7Exclusive)
                {
                    NavToDailyReward();
                    return;
                }
                OpenHeroPurchasePopup(hero);
                return;
            }

            if (hero == _inventory.SelectedHeroIndex) return;
            _inventory.TrySelectHero(hero);
            if (_audioService.HasReloadClip) PlayReloadSFX();
            else PlayClickSFX();
            RefreshHeroesUI();
            RefreshGunsUI();
            RefreshHeroDisplays();
        }

        /// <summary>
        /// [OOP: IUpgradeable Action]
        /// Tombol UPGRADE (LV 1 -> LV 5) di layar HEROES: memakai Cash untuk menaikkan HP, ATK, &amp; Magasin Hero!
        /// </summary>
        public void OnHeroUpgradeButton()
        {
            int hero = Mathf.Clamp(_previewHeroIndex, 0, HeroCatalog.Count - 1);
            HeroProfile info = HeroCatalog.Get(hero);

            if (!_inventory.IsHeroUnlocked(hero))
            {
                PlayErrorSFX();
                ShowToast(ToastKind.Warning, Tr("LOCKED"), TrF("Unlock {0} first to upgrade.", info.Name));
                return;
            }

            if (_inventory.IsHeroMaxLevel(hero))
            {
                PlayClickSFX();
                ShowToast(ToastKind.Info, Tr("MAX LEVEL"), TrF("{0} is already at MAX LV.5!", info.Name));
                return;
            }

            int cost = _inventory.GetNextHeroUpgradeCost(hero);
            if (_inventory.Cash < cost)
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(cost);
                return;
            }

            if (_inventory.TryUpgradeHero(hero))
            {
                int newLv = _inventory.GetHeroLevel(hero);
                PlayPurchaseSFX();
                UpdateMoneyDisplay();
                RefreshHeroesUI();
                RefreshGunsUI();
                RefreshShopUI();
                if (menuV13 != null) menuV13.RefreshAll();
                ShowToast(ToastKind.Success, TrF("{0} LV.{1}!", info.Name, newLv), Tr("HP, ATK & Signature Mag upgraded!"));
            }
        }

        private void OpenHeroPurchasePopup(int hero)
        {
            HeroProfile info = HeroCatalog.Get(hero);
            int price = info.UnlockPrice;
            if (price <= 0) return;

            if (_inventory.Cash < price)
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(price);
                return;
            }

            PlayClickSFX();
            Sprite art = HeroArt(hero);
            if (art != null) SetPopupArt(confirmBuyArtImage, art, true);
            SetTextArray(confirmBuyNameTexts, info.Name);
            if (confirmBuySubText != null) confirmBuySubText.text = $"{Tr(info.Role)}  •  {WeaponCatalog.Get(info.SignatureWeaponIndex).Name}";
            SetTextArray(confirmBuyPriceTexts, FormatCash(price));
            ShowModal(ModalType.ConfirmBuy);
            _pendingHeroPurchase = hero;
            _pendingGunPurchase = -1;
        }

        private void CompleteHeroPurchase(int hero)
        {
            _pendingHeroPurchase = -1;
            HeroProfile info = HeroCatalog.Get(hero);
            if (!_inventory.TryBuyHero(hero))
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(info.UnlockPrice);
                return;
            }

            _previewHeroIndex = hero;
            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshShopUI();
            RefreshHeroesUI();
            RefreshGunsUI();
            OpenUnlockSuccessPopup(hero);
        }

        /// <summary>Memperbarui seluruh tampilan ikon &amp; nama Hero di luar layar Heroes (Main Menu, Deploy, dll.).</summary>
        public void RefreshHeroDisplays()
        {
            int selected = _inventory.SelectedHeroIndex;
            Sprite art = HeroArt(selected);
            if (heroDisplayImages != null && art != null)
            {
                foreach (Image img in heroDisplayImages)
                    if (img != null) img.sprite = art;
            }
            SetTextArray(heroDisplayNameTexts, HeroCatalog.Get(selected).Name);
        }

        /// <summary>Mengatur indeks preview Hero untuk keperluan uji coba otomatis di Editor.</summary>
        public void SetPreviewHeroForTest(int heroIndex)
        {
            _previewHeroIndex = Mathf.Clamp(heroIndex, 0, HeroCatalog.Count - 1);
        }

        public void RefreshHeroesUI()
        {
            if (heroesUI == null || heroesUI.slots == null || heroesUI.slots.Length == 0) return;

            int heroIdx = Mathf.Clamp(_previewHeroIndex, 0, HeroCatalog.Count - 1);
            HeroProfile info = HeroCatalog.Get(heroIdx);
            WeaponInfo sigGun = WeaponCatalog.Get(info.SignatureWeaponIndex);
            bool unlocked = _inventory.IsHeroUnlocked(heroIdx);
            bool selected = unlocked && heroIdx == _inventory.SelectedHeroIndex;
            int level = _inventory.GetHeroLevel(heroIdx);
            int upgCost = _inventory.GetNextHeroUpgradeCost(heroIdx);
            bool isMaxLv = _inventory.IsHeroMaxLevel(heroIdx);

            int curHp = info.GetUpgradedMaxHp(level);
            int curAtk = info.GetUpgradedAttackPower(level);
            int curMag = Mathf.RoundToInt(sigGun.MagSize * HeroUpgradeRules.GetMagMultiplier(level));

            SetTextArray(heroesUI.nameTexts, info.Name);
            if (heroesUI.tagBadge != null) heroesUI.tagBadge.SetText(TrF("HERO {0} / 7", heroIdx + 1));
            if (heroesUI.lockedTag != null) heroesUI.lockedTag.SetActive(!unlocked);
            if (heroDossierNumText == null) SetNamePlate(heroesUI, unlocked);
            if (heroesUI.previewLock != null) heroesUI.previewLock.SetActive(false);

            Image art = heroesUI.previewArt;
            Sprite cutoutSp = (heroPreviewCutoutSprites != null && heroIdx < heroPreviewCutoutSprites.Length) ? heroPreviewCutoutSprites[heroIdx] : null;
            Sprite cardSprite = cutoutSp != null ? cutoutSp : ((heroCardSprites != null && heroIdx < heroCardSprites.Length) ? heroCardSprites[heroIdx] : null);
            Sprite artSprite = cardSprite != null ? cardSprite : (HeroArt(heroIdx) ?? heroLockedSprite);
            if (art != null && artSprite != null)
            {
                art.sprite = artSprite;
                art.color = unlocked ? Color.white : new Color(0.55f, 0.58f, 0.65f, 0.92f);
                if (cardSprite != null)
                {
                    art.preserveAspect = false;
                    art.rectTransform.localScale = Vector3.one;
                    art.rectTransform.sizeDelta = new Vector2(436f, 514f);
                }
                else
                {
                    art.rectTransform.sizeDelta = new Vector2(artSprite.rect.width * HeroPreviewScale, artSprite.rect.height * HeroPreviewScale);
                }
            }

            if (previewCardAnimator != null) previewCardAnimator.SetTheme(heroIdx, unlocked);
            if (slotCardAnimators != null)
            {
                for (int i = 0; i < slotCardAnimators.Length; i++)
                    if (slotCardAnimators[i] != null)
                        slotCardAnimators[i].SetHighlighted(heroIdx == i || i == _inventory.SelectedHeroIndex);
            }

            if (heroDossierNumText != null) heroDossierNumText.text = $"#0{heroIdx + 1}";
            if (heroDossierRoleText != null) heroDossierRoleText.text = $"{Tr("SURVIVOR")}  //  {Tr(info.Role)}";
            if (heroLevelBadgeText != null) heroLevelBadgeText.text = unlocked ? $"LV.{level} / 5" : (info.IsDay7Exclusive ? "DAY 7" : "LOCKED");
            if (heroCardSubtitleText != null) heroCardSubtitleText.text = Tr(info.Callsign);
            if (heroStatsHeaderSubText != null) heroStatsHeaderSubText.text = unlocked ? $"// LV.{level}  •  {Tr(info.Role)}" : $"// {Tr(info.Role)}";
            if (heroRoleDescText != null) heroRoleDescText.text = Tr(info.RoleDescription);
            if (heroTraitTitleText != null) heroTraitTitleText.text = Tr(info.TraitTitle);
            if (heroTraitDescText != null) heroTraitDescText.text = Tr(info.TraitDescription);
            string gunDmgLabel = sigGun.Index == 2
                ? $"{Mathf.RoundToInt(16 * HeroUpgradeRules.GetAtkMultiplier(level))}x7"
                : (sigGun.Index == 6 ? $"{Mathf.RoundToInt(52 * HeroUpgradeRules.GetAtkMultiplier(level))} AoE" : curAtk.ToString());
            if (heroRecGunNameText != null) heroRecGunNameText.text = Tr(info.RecommendedGunLabel);
            if (heroRecGunNoteText != null) heroRecGunNoteText.text = $"{gunDmgLabel} DMG · {curMag} MAG · {sigGun.FireRateRpm} RPM\n{Tr(sigGun.PerkTitle)}";
            if (heroRecGunIcon != null && gunSprites != null && info.SignatureWeaponIndex < gunSprites.Length && gunSprites[info.SignatureWeaponIndex] != null)
            {
                heroRecGunIcon.sprite = gunSprites[info.SignatureWeaponIndex];
                heroRecGunIcon.preserveAspect = true;
            }
            if (heroStatusHeaderText != null)
            {
                heroStatusHeaderText.text = !unlocked
                    ? (info.IsDay7Exclusive ? Tr("STATUS: DAY 7 DAILY REWARD") : TrF("STATUS: LOCKED ({0} CASH)", FormatCash(info.UnlockPrice)))
                    : (selected ? TrF("STATUS: ACTIVE  •  LV.{0} / 5", level) : TrF("STATUS: OWNED  •  LV.{0} / 5", level));
                heroStatusHeaderText.color = !unlocked ? new Color(1f, 0.55f, 0.45f, 1f) : (selected ? new Color(0.48f, 0.92f, 0.45f, 1f) : new Color(1f, 0.84f, 0.30f, 1f));
            }
            if (heroThemedAccents != null)
            {
                for (int i = 0; i < heroThemedAccents.Length; i++)
                    if (heroThemedAccents[i] != null) heroThemedAccents[i].color = info.ThemeColor;
            }

            SetStat(heroesUI, 0, curHp.ToString(), curHp, HeroCatalog.StatMaxValues[0]);
            SetStat(heroesUI, 1, curAtk.ToString(), curAtk, HeroCatalog.StatMaxValues[1]);
            SetStat(heroesUI, 2, info.MoveSpeed.ToString(), info.MoveSpeed, HeroCatalog.StatMaxValues[2]);

            for (int i = 0; i < heroesUI.slots.Length; i++)
            {
                ItemSlotUI slot = heroesUI.slots[i];
                bool slotOwned = _inventory.IsHeroUnlocked(i);
                if (slot != null && slot.unlockedVisuals != null) slot.unlockedVisuals.SetActive(slotOwned);
                if (slot != null && slot.lockedVisuals != null) slot.lockedVisuals.SetActive(!slotOwned);
                SetItemSlotState(slot, heroIdx == i, slotOwned && i == _inventory.SelectedHeroIndex);

                if (heroSlotLevelTexts != null && i < heroSlotLevelTexts.Length && heroSlotLevelTexts[i] != null)
                {
                    HeroProfile sp = HeroCatalog.Get(i);
                    heroSlotLevelTexts[i].text = slotOwned
                        ? $"LV.{_inventory.GetHeroLevel(i)}"
                        : (sp.IsDay7Exclusive ? "DAY 7" : $"${FormatCash(sp.UnlockPrice)}");
                    heroSlotLevelTexts[i].color = slotOwned ? new Color(1f, 0.86f, 0.28f, 1f) : new Color(1f, 0.56f, 0.45f, 1f);
                }
            }

            // Tombol utama kanan: UNLOCK ($harga) / DAY 7 CHEST / SELECT / SELECTED
            bool buyable = !unlocked && !info.IsDay7Exclusive && info.UnlockPrice > 0;
            bool canAffordHero = _inventory.Cash >= info.UnlockPrice;
            if (!unlocked)
            {
                string lbl = buyable ? string.Empty : Tr("DAY 7 CHEST");
                SetActionButton(heroesUI, lbl, false, buyable, buyable ? canAffordHero : true, true);
                SetTextArray(heroesUI.unlockPriceTexts, FormatCash(info.UnlockPrice));
                SetPriceColor(heroesUI.unlockPriceTexts, canAffordHero);
            }
            else if (selected)
            {
                SetActionButton(heroesUI, Tr("SELECTED"), true, false, true, true);
            }
            else
            {
                SetActionButton(heroesUI, Tr("SELECT"), false, false, true, true);
            }

            // Tombol UPGRADE LV 1–5 di sebelah kiri bawah!
            RefreshHeroUpgradeButton(unlocked, level, isMaxLv, upgCost);

            if (heroesUI.hintText != null)
                heroesUI.hintText.text = !unlocked
                    ? Tr(info.IsDay7Exclusive ? "Claim Day 7 Daily Chest to unlock VEX!" : "Unlock Hero & Signature Weapon with Cash.")
                    : (isMaxLv ? Tr("Maximum power reached (LV.5)!") : Tr("Upgrade Hero to boost HP, ATK & Mag!"));

            FitArt(mainMenuGunArt, EquippedGunSprite, 210f, 110f);
            RefreshMainMenuV9Loadout();
        }

        private void RefreshHeroUpgradeButton(bool unlocked, int level, bool isMaxLv, int upgCost)
        {
            if (heroUpgradeButton == null) return;
            bool canAfford = _inventory.Cash >= upgCost;
            bool activeUpgrade = unlocked && !isMaxLv;

            heroUpgradeButton.interactable = true;
            if (heroUpgradeButtonImage != null)
            {
                heroUpgradeButtonImage.color = !unlocked
                    ? new Color(0.18f, 0.20f, 0.25f, 0.92f)
                    : (isMaxLv
                        ? new Color(0.16f, 0.46f, 0.26f, 1f)
                        : (canAfford ? new Color(0.95f, 0.68f, 0.08f, 1f) : new Color(0.32f, 0.26f, 0.22f, 0.95f)));
            }
            if (heroUpgradeTitleText != null)
            {
                heroUpgradeTitleText.text = !unlocked
                    ? Tr("UPGRADE LOCKED")
                    : (isMaxLv ? Tr("MAX LEVEL") : TrF("UPGRADE TO LV.{0}", level + 1));
                heroUpgradeTitleText.color = activeUpgrade && canAfford ? new Color(0.08f, 0.07f, 0.05f, 1f) : Color.white;
            }
            if (heroUpgradeCostText != null)
            {
                heroUpgradeCostText.text = !unlocked
                    ? Tr("UNLOCK HERO FIRST")
                    : (isMaxLv ? "LV.5  •  +75% POWER" : $"${FormatCash(upgCost)}   •   +15% HP / ATK / MAG");
                heroUpgradeCostText.color = !unlocked
                    ? new Color(0.65f, 0.70f, 0.78f, 1f)
                    : (isMaxLv
                        ? new Color(0.75f, 1f, 0.75f, 1f)
                        : (canAfford ? new Color(0.12f, 0.10f, 0.06f, 1f) : new Color(1f, 0.45f, 0.45f, 1f)));
            }
        }

        // ==================== HELPER UI SLOT & TOMBOL ====================

        private void SetNamePlate(ItemScreenUI ui, bool owned)
        {
            Sprite plate = owned ? namePlateOwnedSprite : namePlateLockedSprite;
            if (ui.namePlate != null && plate != null) ui.namePlate.sprite = plate;
        }

        private static void SetStat(ItemScreenUI ui, int row, string label, float value, float max)
        {
            if (ui.statValues != null && row < ui.statValues.Length && ui.statValues[row] != null) ui.statValues[row].text = label;
            if (ui.statFills != null && row < ui.statFills.Length) SetStatFill(ui.statFills[row], value, max);
        }

        private void SetItemSlotState(ItemSlotUI slot, bool previewed, bool equipped)
        {
            if (slot == null) return;
            if (slot.focusBorder != null) slot.focusBorder.SetActive(previewed);
            if (slot.check != null) slot.check.SetActive(equipped);
            Sprite strip = equipped ? slotStripRedSprite : slotStripDarkSprite;
            if (slot.strip != null && strip != null) slot.strip.sprite = strip;
        }

        private void SetActionButton(ItemScreenUI ui, string label, bool showCheck, bool showUnlock, bool green, bool interactable)
        {
            if (ui.actionButton != null)
            {
                ui.actionButton.SetText(label);
                ui.actionButton.SetLabelOffsetX(showCheck ? 36f : 0f);
                Button button = ui.actionButton.GetComponent<Button>();
                ButtonSkin skin = green ? actionGreenSkin : actionDarkSkin;
                if (skin != null) skin.ApplyTo(button);
                if (button != null) button.interactable = interactable;
            }
            if (ui.actionCheck != null) ui.actionCheck.SetActive(showCheck);
            if (ui.unlockContent != null) ui.unlockContent.SetActive(showUnlock);
        }

        private static void SetPriceColor(TextMeshProUGUI[] priceTexts, bool canAfford)
        {
            if (priceTexts == null) return;
            foreach (var t in priceTexts)
            {
                if (t == null || t.name.EndsWith("_Shadow")) continue;
                t.color = canAfford ? new Color(1f, 0.824f, 0.102f, 1f) : new Color(1f, 0.416f, 0.416f, 1f);
            }
        }
    }
}
