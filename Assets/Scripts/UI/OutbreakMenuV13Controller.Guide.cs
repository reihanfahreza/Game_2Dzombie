using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakMenuV13Controller"/> khusus menangani Popup Survival Guide
    /// (Home, Cara Bermain, Misi, Katalog &amp; Dossier 6 Zombie, 7 Hero, 7 Senjata Khas, Medkit, dan Ammo Box).
    /// </summary>
    public partial class OutbreakMenuV13Controller
    {
        public void OpenGuideHome() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Home; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideHowToPlay() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.HowToPlay; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideMissions() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Missions; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideZombies() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Zombies; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideHeroes() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.HeroesGrid; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideGuns() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.GunsGrid; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideMedkit() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Medkit; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideAmmoBox() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.AmmoBox; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }

        public void GuideBackButton()
        {
            uiManager?.PlayClickSFX();
            if (_guidePage == GuideV13Page.HeroesDetail) _guidePage = GuideV13Page.HeroesGrid;
            else if (_guidePage == GuideV13Page.GunsDetail) _guidePage = GuideV13Page.GunsGrid;
            else if (_guidePage == GuideV13Page.ZombieDetail) _guidePage = GuideV13Page.Zombies;
            else _guidePage = GuideV13Page.Home;
            RefreshGuidePopup();
        }

        public void GuideHeroFilterOwn0() { uiManager?.PlayClickSFX(); _heroFilterOwn = 0; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterOwn1() { uiManager?.PlayClickSFX(); _heroFilterOwn = 1; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterOwn2() { uiManager?.PlayClickSFX(); _heroFilterOwn = 2; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole0() { uiManager?.PlayClickSFX(); _heroFilterRole = 0; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole1() { uiManager?.PlayClickSFX(); _heroFilterRole = 1; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole2() { uiManager?.PlayClickSFX(); _heroFilterRole = 2; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole3() { uiManager?.PlayClickSFX(); _heroFilterRole = 3; RefreshGuideHeroGrid(); }

        public void GuideGunFilterOwn0() { uiManager?.PlayClickSFX(); _gunFilterOwn = 0; RefreshGuideGunGrid(); }
        public void GuideGunFilterOwn1() { uiManager?.PlayClickSFX(); _gunFilterOwn = 1; RefreshGuideGunGrid(); }
        public void GuideGunFilterOwn2() { uiManager?.PlayClickSFX(); _gunFilterOwn = 2; RefreshGuideGunGrid(); }
        public void GuideGunFilterType0() { uiManager?.PlayClickSFX(); _gunFilterType = 0; RefreshGuideGunGrid(); }
        public void GuideGunFilterType1() { uiManager?.PlayClickSFX(); _gunFilterType = 1; RefreshGuideGunGrid(); }
        public void GuideGunFilterType2() { uiManager?.PlayClickSFX(); _gunFilterType = 2; RefreshGuideGunGrid(); }
        public void GuideGunFilterType3() { uiManager?.PlayClickSFX(); _gunFilterType = 3; RefreshGuideGunGrid(); }
        public void GuideGunFilterType4() { uiManager?.PlayClickSFX(); _gunFilterType = 4; RefreshGuideGunGrid(); }
        public void GuideGunFilterType5() { uiManager?.PlayClickSFX(); _gunFilterType = 5; RefreshGuideGunGrid(); }
        public void GuideGunFilterType6() { uiManager?.PlayClickSFX(); _gunFilterType = 6; RefreshGuideGunGrid(); }
        public void GuideGunFilterType7() { uiManager?.PlayClickSFX(); _gunFilterType = 7; RefreshGuideGunGrid(); }

        public void OpenGuideHeroDetail0() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 0; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail1() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 1; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail2() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 2; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail3() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 3; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail4() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 4; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail5() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 5; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail6() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 6; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }

        public void OpenGuideGunDetail0() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 0; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail1() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 1; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail2() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 2; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail3() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 3; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail4() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 4; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail5() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 5; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail6() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 6; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }

        public void GuideZombieFilterRole0() { uiManager?.PlayClickSFX(); _zombieFilterRole = 0; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole1() { uiManager?.PlayClickSFX(); _zombieFilterRole = 1; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole2() { uiManager?.PlayClickSFX(); _zombieFilterRole = 2; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole3() { uiManager?.PlayClickSFX(); _zombieFilterRole = 3; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole4() { uiManager?.PlayClickSFX(); _zombieFilterRole = 4; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole5() { uiManager?.PlayClickSFX(); _zombieFilterRole = 5; RefreshGuideZombieGrid(); }
        public void GuideZombieFilterRole6() { uiManager?.PlayClickSFX(); _zombieFilterRole = 6; RefreshGuideZombieGrid(); }

        public void OpenGuideZombieDetail0() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 0; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }
        public void OpenGuideZombieDetail1() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 1; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }
        public void OpenGuideZombieDetail2() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 2; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }
        public void OpenGuideZombieDetail3() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 3; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }
        public void OpenGuideZombieDetail4() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 4; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }
        public void OpenGuideZombieDetail5() { uiManager?.PlayClickSFX(); _guideZombieDetailIdx = 5; _guidePage = GuideV13Page.ZombieDetail; RefreshGuidePopup(); }

        private void RefreshGuidePopup()
        {
            if (uiManager == null) return;

            int activeNav = _guidePage switch
            {
                GuideV13Page.Home => 0,
                GuideV13Page.HowToPlay => 1,
                GuideV13Page.Missions => 2,
                GuideV13Page.Zombies => 3,
                GuideV13Page.ZombieDetail => 3,
                GuideV13Page.HeroesGrid => 4,
                GuideV13Page.HeroesDetail => 4,
                GuideV13Page.GunsGrid => 5,
                GuideV13Page.GunsDetail => 5,
                GuideV13Page.Medkit => 6,
                GuideV13Page.AmmoBox => 7,
                _ => 0
            };

            if (guideNavImages != null)
            {
                bool hasSprites = guideNavActiveSprite != null && guideNavInactiveSprite != null;
                for (int i = 0; i < guideNavImages.Length; i++)
                {
                    bool on = i == activeNav;
                    if (guideNavImages[i] != null)
                    {
                        if (hasSprites) { guideNavImages[i].sprite = on ? guideNavActiveSprite : guideNavInactiveSprite; guideNavImages[i].color = Color.white; }
                        else guideNavImages[i].color = on ? ColRed : ColDarkBtn;
                    }
                    if (guideNavTexts != null && i < guideNavTexts.Length && guideNavTexts[i] != null)
                        guideNavTexts[i].color = on ? Color.white : ColSoftText;
                    if (guideNavActiveStrips != null && i < guideNavActiveStrips.Length && guideNavActiveStrips[i] != null)
                        guideNavActiveStrips[i].SetActive(!hasSprites && on);
                }
            }

            if (guidePagePanels != null)
            {
                int pageIdx = (int)_guidePage;
                for (int i = 0; i < guidePagePanels.Length; i++)
                    if (guidePagePanels[i] != null) guidePagePanels[i].SetActive(i == pageIdx);
            }

            ZombieGuideEntry[] zombies = GameGuideCatalog.Zombies;
            string title = _guidePage switch
            {
                GuideV13Page.Home => Tr("SURVIVAL GUIDE"),
                GuideV13Page.HowToPlay => Tr("HOW TO PLAY"),
                GuideV13Page.Missions => Tr("MISSIONS & STARS"),
                GuideV13Page.Zombies => Tr("ZOMBIES"),
                GuideV13Page.HeroesGrid => Tr("HEROES"),
                GuideV13Page.GunsGrid => Tr("GUNS"),
                GuideV13Page.Medkit => "MEDKIT",
                GuideV13Page.AmmoBox => Tr("AMMO BOX"),
                GuideV13Page.HeroesDetail => HeroCatalog.Get(_guideHeroDetailIdx).Name,
                GuideV13Page.GunsDetail => WeaponCatalog.Get(_guideGunDetailIdx).Name,
                GuideV13Page.ZombieDetail => zombies[Mathf.Clamp(_guideZombieDetailIdx, 0, zombies.Length - 1)].Name,
                _ => Tr("SURVIVAL GUIDE")
            };
            string sub = _guidePage switch
            {
                GuideV13Page.Home => Tr("Everything you need to stay alive"),
                GuideV13Page.Zombies => Tr("6 infected types  •  click a card for intel & counter tips"),
                GuideV13Page.ZombieDetail => Tr("ZOMBIE DOSSIER"),
                GuideV13Page.HeroesGrid => Tr("7 heroes  •  click a card for details"),
                GuideV13Page.GunsGrid => Tr("7 guns  •  click a card for details"),
                GuideV13Page.Medkit => Tr("ITEM"),
                GuideV13Page.AmmoBox => Tr("ITEM"),
                GuideV13Page.HeroesDetail => Tr("HEROES"),
                GuideV13Page.GunsDetail => Tr("GUNS"),
                _ => string.Empty
            };

            SetTexts(guidePageTitleTexts, title);
            if (guidePageSubText != null) guidePageSubText.text = sub;
            if (guideBackBtnObj != null) guideBackBtnObj.SetActive(_guidePage != GuideV13Page.Home);
            if (guideBackBtnText != null)
            {
                bool isDetail = _guidePage == GuideV13Page.HeroesDetail || _guidePage == GuideV13Page.GunsDetail || _guidePage == GuideV13Page.ZombieDetail;
                guideBackBtnText.text = isDetail ? Tr("BACK") : Tr("HOME");
            }

            if (_guidePage == GuideV13Page.HeroesGrid) RefreshGuideHeroGrid();
            else if (_guidePage == GuideV13Page.GunsGrid) RefreshGuideGunGrid();
            else if (_guidePage == GuideV13Page.HeroesDetail) RefreshGuideHeroDetail();
            else if (_guidePage == GuideV13Page.GunsDetail) RefreshGuideGunDetail();
            else if (_guidePage == GuideV13Page.Zombies) RefreshGuideZombieGrid();
            else if (_guidePage == GuideV13Page.ZombieDetail) RefreshGuideZombieDetail();
        }

        private void RefreshGuideHeroGrid()
        {
            PaintFilterChips(heroFilter1Images, heroFilter1Texts, _heroFilterOwn);
            PaintFilterChips(heroFilter2Images, heroFilter2Texts, _heroFilterRole);
            if (heroGridCards == null || uiManager == null) return;

            for (int i = 0; i < heroGridCards.Length; i++)
            {
                var card = heroGridCards[i];
                if (card == null || card.root == null) continue;
                bool owned = uiManager.IsHeroOwned(i);
                bool eq = uiManager.SelectedHeroIndex == i;
                bool passOwn = _heroFilterOwn == 0 || (_heroFilterOwn == 1 && owned) || (_heroFilterOwn == 2 && !owned);
                // Role groups covering all 7 Heroes: 0=ALL, 1=ASSAULT (ALEKK/ERIKA/REX), 2=SPECIALIST (VEX/LUNA/NOVA), 3=TANK (HANK)
                bool passRole = _heroFilterRole == 0
                    || (_heroFilterRole == 1 && (i == 0 || i == 1 || i == 2))
                    || (_heroFilterRole == 2 && (i == 3 || i == 4 || i == 5))
                    || (_heroFilterRole == 3 && i == 6);
                card.root.SetActive(passOwn && passRole);
                if (!passOwn || !passRole) continue;

                if (card.frameImage != null) card.frameImage.color = owned ? HeroCatalog.Get(i).GuideColor : new Color(0.33f, 0.33f, 0.36f, 1f);
                Sprite sp = owned ? uiManager.GetHeroCardSprite(i) : uiManager.GetHeroLockedSprite();
                if (card.artImage != null && sp != null)
                {
                    card.artImage.sprite = sp;
                    card.artImage.rectTransform.localScale = Vector3.one;
                    card.artImage.preserveAspect = !owned;
                    card.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                }
                if (card.lockIcon != null) card.lockIcon.SetActive(!owned);
                if (card.checkBadge != null) card.checkBadge.SetActive(eq);
                if (card.priceChip != null) card.priceChip.SetActive(!owned);
                if (card.priceText != null && !owned)
                {
                    HeroProfile hp = HeroCatalog.Get(i);
                    card.priceText.text = hp.IsDay7Exclusive
                        ? Tr("DAY 7 CHEST")
                        : hp.UnlockPrice.ToString("N0").Replace(',', '.');
                }
                if (card.nameText != null) card.nameText.color = owned ? Color.white : ColMuted;
            }
        }

        private void RefreshGuideGunGrid()
        {
            PaintFilterChips(gunFilter1Images, gunFilter1Texts, _gunFilterOwn);
            PaintFilterChips(gunFilter2Images, gunFilter2Texts, _gunFilterType);
            if (gunGridCards == null || uiManager == null) return;

            for (int i = 0; i < gunGridCards.Length; i++)
            {
                var card = gunGridCards[i];
                if (card == null || card.root == null) continue;
                bool owned = uiManager.IsGunOwned(i);
                bool eq = uiManager.ActiveGunIndex == i;
                bool passOwn = _gunFilterOwn == 0 || (_gunFilterOwn == 1 && owned) || (_gunFilterOwn == 2 && !owned);
                bool passType = _gunFilterType == 0 || (_gunFilterType == i + 1);
                card.root.SetActive(passOwn && passType);
                if (!passOwn || !passType) continue;

                if (card.frameImage != null) card.frameImage.color = owned ? WeaponCatalog.Get(i).GuideColor : new Color(0.33f, 0.33f, 0.36f, 1f);
                Sprite sp = owned
                    ? uiManager.GetGunSprite(i)
                    : (gunSilhouetteSprites != null && i < gunSilhouetteSprites.Length ? gunSilhouetteSprites[i] : uiManager.GetGunSprite(i));
                if (card.artImage != null && sp != null)
                {
                    OutbreakUIManager.FitArt(card.artImage, sp, 166f, 102f);
                    card.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                }
                if (card.lockIcon != null) card.lockIcon.SetActive(!owned);
                if (card.checkBadge != null) card.checkBadge.SetActive(eq);
                if (card.priceChip != null) card.priceChip.SetActive(!owned);
                if (card.priceText != null && !owned)
                    card.priceText.text = i == 1 ? Tr("DAY 7 CHEST") : uiManager.GetGunPrice(i).ToString("N0").Replace(',', '.');
                if (card.nameText != null) card.nameText.color = owned ? Color.white : ColMuted;
            }
        }

        private void RefreshGuideHeroDetail()
        {
            HeroProfile info = HeroCatalog.Get(_guideHeroDetailIdx);
            int h = info.Index;
            bool owned = uiManager.IsHeroOwned(h);
            bool eq = uiManager.SelectedHeroIndex == h;
            int lv = uiManager.GetHeroLevel(h);
            Sprite sp = uiManager.GetHeroSlotSprite(h);
            if (heroDetailArtImage != null && sp != null)
            {
                heroDetailArtImage.sprite = sp;
                heroDetailArtImage.rectTransform.localScale = Vector3.one;
                heroDetailArtImage.preserveAspect = false;
            }
            SetTexts(heroDetailNameTexts, info.Name);
            if (heroDetailTag1Text != null) heroDetailTag1Text.text = Tr(info.RoleFilterLabel);
            if (heroDetailTag2Text != null) heroDetailTag2Text.text = eq ? Tr("EQUIPPED") : (owned ? $"LV.{lv}" : Tr("LOCKED"));
            if (heroDetailTag2Bg != null) heroDetailTag2Bg.color = eq ? ColToxic : (owned ? ColHazard : ColDarkBtn);
            if (heroDetailAboutText != null) heroDetailAboutText.text = Tr(info.GuideAboutText);

            int[] vals = { info.GetUpgradedMaxHp(lv), info.GetUpgradedAttackPower(lv), info.MoveSpeed };
            Color[] cols = { new Color(0.898f, 0.224f, 0.208f, 1f), new Color(1f, 0.561f, 0f, 1f), ColHazard };
            FillDetailStatRows(heroDetailStatRows, vals, new[] { vals[0].ToString(), vals[1].ToString(), vals[2].ToString() }, HeroCatalog.StatMaxValues, cols);

            for (int i = 0; i < HeroCatalog.Count; i++)
            {
                bool rowOwned = uiManager.IsHeroOwned(i);
                bool rowEq = uiManager.SelectedHeroIndex == i;
                if (heroDetailRosterBorders != null && i < heroDetailRosterBorders.Length && heroDetailRosterBorders[i] != null)
                    heroDetailRosterBorders[i].color = i == h ? ColGold : ColInk;
                if (heroDetailRosterStatusTexts != null && i < heroDetailRosterStatusTexts.Length && heroDetailRosterStatusTexts[i] != null)
                {
                    heroDetailRosterStatusTexts[i].text = rowEq ? Tr("EQUIPPED") : (rowOwned ? $"LV.{uiManager.GetHeroLevel(i)}" : Tr("LOCKED"));
                    heroDetailRosterStatusTexts[i].color = rowEq ? Color.white : (rowOwned ? ColInk : ColGold);
                }
                if (heroDetailRosterStatusBgs != null && i < heroDetailRosterStatusBgs.Length && heroDetailRosterStatusBgs[i] != null)
                    heroDetailRosterStatusBgs[i].color = rowEq ? ColToxic : (rowOwned ? ColHazard : ColDarkBtn);
            }
        }

        private void RefreshGuideGunDetail()
        {
            WeaponInfo info = WeaponCatalog.Get(_guideGunDetailIdx);
            int g = info.Index;
            bool owned = uiManager.IsGunOwned(g);
            bool eq = uiManager.ActiveGunIndex == g;
            Sprite sp = uiManager.GetGunSprite(g);
            if (gunDetailArtImage != null && sp != null) OutbreakUIManager.FitArt(gunDetailArtImage, sp, 320f, 180f);
            SetTexts(gunDetailNameTexts, info.Name);
            if (gunDetailTag1Text != null) gunDetailTag1Text.text = Tr(info.GuideTypeFilter);
            if (gunDetailTag2Text != null) gunDetailTag2Text.text = eq ? Tr("EQUIPPED") : (owned ? Tr("OWNED") : Tr("LOCKED"));
            if (gunDetailTag2Bg != null) gunDetailTag2Bg.color = eq ? ColToxic : (owned ? ColHazard : ColDarkBtn);
            if (gunDetailAboutText != null) gunDetailAboutText.text = Tr(info.GuideAboutText);

            int[] vals = { info.DamageDisplayValue, info.MagSize, info.FireRateRpm };
            string[] lbls = { info.DamageLabel, vals[1].ToString(), vals[2].ToString() };
            Color[] cols = { new Color(1f, 0.561f, 0f, 1f), ColHazard, new Color(0.486f, 0.710f, 0.094f, 1f) };
            FillDetailStatRows(gunDetailStatRows, vals, lbls, WeaponCatalog.StatMaxValues, cols);

            for (int i = 0; i < WeaponCatalog.Count; i++)
            {
                bool rowOwned = uiManager.IsGunOwned(i);
                bool rowEq = uiManager.ActiveGunIndex == i;
                if (gunDetailRosterBorders != null && i < gunDetailRosterBorders.Length && gunDetailRosterBorders[i] != null)
                    gunDetailRosterBorders[i].color = i == g ? ColGold : ColInk;
                if (gunDetailRosterStatusTexts != null && i < gunDetailRosterStatusTexts.Length && gunDetailRosterStatusTexts[i] != null)
                {
                    gunDetailRosterStatusTexts[i].text = rowEq ? Tr("EQUIPPED")
                        : (rowOwned ? Tr("OWNED") : (i == 1 ? Tr("DAY 7 CHEST") : uiManager.GetGunPrice(i).ToString("N0").Replace(',', '.')));
                    gunDetailRosterStatusTexts[i].color = rowEq ? Color.white : (rowOwned ? ColInk : ColGold);
                }
                if (gunDetailRosterStatusBgs != null && i < gunDetailRosterStatusBgs.Length && gunDetailRosterStatusBgs[i] != null)
                    gunDetailRosterStatusBgs[i].color = rowEq ? ColToxic : (rowOwned ? ColHazard : ColDarkBtn);
            }
        }

        private void RefreshGuideZombieGrid()
        {
            PaintFilterChips(zombieFilterRoleImages, zombieFilterRoleTexts, _zombieFilterRole);
            if (zombieGridCards == null) return;
            for (int i = 0; i < zombieGridCards.Length; i++)
                if (zombieGridCards[i] != null)
                    zombieGridCards[i].SetActive(_zombieFilterRole == 0 || (_zombieFilterRole == i + 1));
        }

        private void RefreshGuideZombieDetail()
        {
            ZombieGuideEntry[] zombies = GameGuideCatalog.Zombies;
            int z = Mathf.Clamp(_guideZombieDetailIdx, 0, zombies.Length - 1);
            ZombieGuideEntry entry = zombies[z];
            Color zCol = entry.ThemeColor;

            if (zombieDetailArtImage != null && zombieSlotSprites != null && z < zombieSlotSprites.Length && zombieSlotSprites[z] != null)
            {
                zombieDetailArtImage.sprite = zombieSlotSprites[z];
                zombieDetailArtImage.preserveAspect = false;
            }
            if (zombieDetailArtBorder != null) zombieDetailArtBorder.color = zCol;
            SetTexts(zombieDetailNameTexts, entry.Name);
            if (zombieDetailRoleBg != null) zombieDetailRoleBg.color = zCol;
            if (zombieDetailRoleText != null)
            {
                zombieDetailRoleText.text = Tr(entry.RoleLabel);
                bool darkTxt = (zCol.r * 0.3f + zCol.g * 0.6f + zCol.b * 0.1f) > 0.55f;
                zombieDetailRoleText.color = darkTxt ? ColInk : Color.white;
            }
            if (zombieDetailMissionText != null) zombieDetailMissionText.text = entry.MissionRange;
            if (zombieDetailAboutText != null) zombieDetailAboutText.text = Tr(entry.AboutText);
            if (zombieDetailCounterTitleText != null) zombieDetailCounterTitleText.text = Tr(entry.CounterTitle);
            if (zombieDetailCounterDescText != null) zombieDetailCounterDescText.text = Tr(entry.CounterDescription);
            if (zombieDetailCounterGunImage != null && uiManager != null)
            {
                Sprite gunSp = uiManager.GetGunSprite(entry.CounterGunIndex);
                if (gunSp != null) OutbreakUIManager.FitArt(zombieDetailCounterGunImage, gunSp, 112f, 58f);
            }

            int hpNorm = z == 5 ? 260 : entry.HpValue;
            int[] vals = { hpNorm, entry.DamageValue, entry.SpeedValue };
            string[] lbls = { entry.HpLabel, entry.DamageValue.ToString(), entry.SpeedValue.ToString() };
            int[] maxs = { 260, 24, 260 };
            Color[] cols = { new Color(0.92f, 0.24f, 0.24f, 1f), new Color(1f, 0.56f, 0.08f, 1f), new Color(0.32f, 0.78f, 1f, 1f) };
            FillDetailStatRows(zombieDetailStatRows, vals, lbls, maxs, cols);

            if (zombieDetailRosterBorders != null)
            {
                for (int i = 0; i < zombieDetailRosterBorders.Length; i++)
                    if (zombieDetailRosterBorders[i] != null) zombieDetailRosterBorders[i].color = i == z ? ColGold : ColInk;
            }
        }

        private static void PaintFilterChips(Image[] imgs, TextMeshProUGUI[] txts, int activeIdx)
        {
            if (imgs == null) return;
            for (int i = 0; i < imgs.Length; i++)
            {
                bool on = i == activeIdx;
                if (imgs[i] != null) imgs[i].color = on ? ColRed : ColDarkBtn;
                if (txts != null && i < txts.Length && txts[i] != null) txts[i].color = on ? Color.white : ColSoftText;
            }
        }

        private static void FillDetailStatRows(GuideStatRowV13[] rows, int[] vals, string[] labels, int[] maxs, Color[] cols)
        {
            if (rows == null) return;
            for (int r = 0; r < rows.Length && r < vals.Length; r++)
            {
                var row = rows[r];
                if (row == null) continue;
                if (row.valueText != null) row.valueText.text = labels[r];
                if (row.segments == null || row.segments.Length == 0) continue;
                int lit = Mathf.Clamp(Mathf.RoundToInt((vals[r] / (float)Mathf.Max(1, maxs[r])) * row.segments.Length), 0, row.segments.Length);
                for (int s = 0; s < row.segments.Length; s++)
                    if (row.segments[s] != null) row.segments[s].color = s < lit ? cols[r] : ColSegOff;
            }
        }
    }
}
