using UnityEngine;
using Outbreak.Core;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakMenuV13Controller"/> khusus menangani Popup Profile:
    /// Tab Overview (koleksi Hero/Senjata + statistik sesi), Popup Ganti Background Profil,
    /// dan Tab About (profil 4 anggota Tim RRBY dari <see cref="GameGuideCatalog"/>).
    /// </summary>
    public partial class OutbreakMenuV13Controller
    {
        public void OpenProfileOverview()
        {
            uiManager?.PlayClickSFX();
            _profileTab = 0;
            SetPopupInternal(MenuV13Popup.Profile);
            RefreshProfilePopup();
        }

        public void OpenProfileAbout()
        {
            uiManager?.PlayClickSFX();
            _profileTab = 1;
            SetPopupInternal(MenuV13Popup.Profile);
            RefreshProfilePopup();
        }

        public void SelectProfileTabOverview() { uiManager?.PlayClickSFX(); _profileTab = 0; RefreshProfilePopup(); }
        public void SelectProfileTabAbout() { uiManager?.PlayClickSFX(); _profileTab = 1; RefreshProfilePopup(); }

        public void OpenProfileBgPicker()
        {
            uiManager?.PlayClickSFX();
            _pendingBgIndex = _selectedBgIndex;
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(true);
            RefreshBgPicker();
        }

        public void CloseProfileBgPicker()
        {
            uiManager?.PlayClickSFX();
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
        }

        public void SelectBgOption0() => TrySelectBgOption(0);
        public void SelectBgOption1() => TrySelectBgOption(1);
        public void SelectBgOption2() => TrySelectBgOption(2);
        public void SelectBgOption3() => TrySelectBgOption(3);
        public void SelectBgOption4() => TrySelectBgOption(4);
        public void SelectBgOption5() => TrySelectBgOption(5);

        private void TrySelectBgOption(int idx)
        {
            int[] reqStars = GameGuideCatalog.ProfileBgStarsRequired;
            if (uiManager == null || idx < 0 || idx >= reqStars.Length) return;
            if (uiManager.TotalStarsEarned < reqStars[idx])
            {
                uiManager.PlayErrorSFX();
                return;
            }
            uiManager.PlayClickSFX();
            _pendingBgIndex = idx;
            RefreshBgPicker();
        }

        public void ApplyProfileBgPicker()
        {
            _selectedBgIndex = _pendingBgIndex;
            uiManager?.PlayClickSFX();
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
            RefreshProfilePopup();
        }

        public void SelectTeamMember0() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 0; RefreshProfileAbout(); }
        public void SelectTeamMember1() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 1; RefreshProfileAbout(); }
        public void SelectTeamMember2() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 2; RefreshProfileAbout(); }
        public void SelectTeamMember3() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 3; RefreshProfileAbout(); }

        public void ProfileClickHero0() => OnProfileHeroClick(0);
        public void ProfileClickHero1() => OnProfileHeroClick(1);
        public void ProfileClickHero2() => OnProfileHeroClick(2);
        public void ProfileClickHero3() => OnProfileHeroClick(3);
        public void ProfileClickHero4() => OnProfileHeroClick(4);
        public void ProfileClickHero5() => OnProfileHeroClick(5);
        public void ProfileClickHero6() => OnProfileHeroClick(6);

        private void OnProfileHeroClick(int idx)
        {
            if (uiManager == null) return;
            if (uiManager.IsHeroOwned(idx))
            {
                uiManager.EquipHeroDirect(idx);
                RefreshAll();
            }
            else
            {
                SetPopupInternal(MenuV13Popup.None);
                uiManager.OpenHeroPreview(idx);
            }
        }

        public void ProfileClickGun0() => OnProfileGunClick(0);
        public void ProfileClickGun1() => OnProfileGunClick(1);
        public void ProfileClickGun2() => OnProfileGunClick(2);
        public void ProfileClickGun3() => OnProfileGunClick(3);
        public void ProfileClickGun4() => OnProfileGunClick(4);
        public void ProfileClickGun5() => OnProfileGunClick(5);
        public void ProfileClickGun6() => OnProfileGunClick(6);

        private void OnProfileGunClick(int idx)
        {
            if (uiManager == null) return;
            if (uiManager.IsGunOwned(idx))
            {
                uiManager.EquipGunDirect(idx);
                RefreshAll();
            }
            else if (idx == 1)
            {
                OpenDailyPopup();
            }
            else
            {
                SetPopupInternal(MenuV13Popup.None);
                uiManager.OpenGunsPreview(idx);
            }
        }

        private void RefreshProfilePopup()
        {
            if (uiManager == null) return;
            bool isOv = _profileTab == 0;
            if (tabOverviewImage != null) tabOverviewImage.sprite = isOv ? tabActiveSprite : tabInactiveSprite;
            if (tabAboutImage != null) tabAboutImage.sprite = isOv ? tabInactiveSprite : tabActiveSprite;
            if (tabOverviewText != null) tabOverviewText.color = isOv ? Color.white : ColMuted;
            if (tabAboutText != null) tabAboutText.color = isOv ? ColMuted : Color.white;
            if (profileOverviewGroup != null) profileOverviewGroup.SetActive(isOv);
            if (profileAboutGroup != null) profileAboutGroup.SetActive(!isOv);

            if (isOv) RefreshProfileOverview();
            else RefreshProfileAbout();
        }

        private void RefreshProfileOverview()
        {
            int stars = uiManager.TotalStarsEarned;
            int cleared = uiManager.TotalMissionsCleared;

            if (profileCardBgImage != null && profileBgSprites != null && _selectedBgIndex < profileBgSprites.Length)
                profileCardBgImage.sprite = profileBgSprites[_selectedBgIndex];
            if (profileCardBgTint != null)
                profileCardBgTint.color = new Color(0f, 0f, 0f, 0f);

            if (profileCardStarsText != null) profileCardStarsText.text = TrF("{0} / 15 STARS", stars);
            if (profileCardMissionsText != null) profileCardMissionsText.text = TrF("{0} / 5 MISSIONS", cleared);

            int ownedHeroes = 0;
            if (collectionHeroSlots != null)
            {
                for (int i = 0; i < collectionHeroSlots.Length; i++)
                {
                    var slot = collectionHeroSlots[i];
                    if (slot == null) continue;
                    bool owned = uiManager.IsHeroOwned(i);
                    bool eq = uiManager.SelectedHeroIndex == i;
                    if (owned) ownedHeroes++;
                    Sprite sp = owned ? uiManager.GetHeroSlotSprite(i) : uiManager.GetHeroLockedSprite();
                    if (slot.artImage != null && sp != null)
                    {
                        slot.artImage.sprite = sp;
                        slot.artImage.rectTransform.localScale = Vector3.one;
                        slot.artImage.preserveAspect = true;
                        slot.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                    }
                    if (slot.lockIcon != null) slot.lockIcon.SetActive(!owned);
                    if (slot.nameText != null) slot.nameText.color = owned ? Color.white : ColMuted;
                    if (slot.borderImage != null) slot.borderImage.color = eq ? ColToxic : ColInk;
                    if (slot.checkBadge != null) slot.checkBadge.SetActive(eq);
                    if (slot.equippedTag != null) slot.equippedTag.SetActive(eq);
                    if (slot.equipButtonObj != null) slot.equipButtonObj.SetActive(owned && !eq);
                    if (slot.priceChip != null) slot.priceChip.SetActive(!owned);
                    if (slot.priceText != null && !owned)
                    {
                        HeroProfile hp = HeroCatalog.Get(i);
                        slot.priceText.text = hp.IsDay7Exclusive ? "DAY 7" : hp.UnlockPrice.ToString("N0").Replace(',', '.');
                    }
                }
            }
            int totalOwnedHeroes = 0;
            for (int h = 0; h < HeroCatalog.Count; h++) if (uiManager.IsHeroOwned(h)) totalOwnedHeroes++;
            if (collectionHeroesCountText != null) collectionHeroesCountText.text = $"{totalOwnedHeroes} / {HeroCatalog.Count}";

            int ownedGuns = 0;
            if (collectionGunSlots != null)
            {
                for (int i = 0; i < collectionGunSlots.Length; i++)
                {
                    var slot = collectionGunSlots[i];
                    if (slot == null) continue;
                    bool owned = uiManager.IsGunOwned(i);
                    bool eq = uiManager.ActiveGunIndex == i;
                    if (owned) ownedGuns++;
                    Sprite sp = owned
                        ? uiManager.GetGunSprite(i)
                        : (gunSilhouetteSprites != null && i < gunSilhouetteSprites.Length ? gunSilhouetteSprites[i] : uiManager.GetGunSprite(i));
                    if (slot.artImage != null && sp != null)
                    {
                        OutbreakUIManager.FitArt(slot.artImage, sp, 104f, 46f);
                        slot.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                    }
                    if (slot.lockIcon != null) slot.lockIcon.SetActive(!owned);
                    if (slot.nameText != null) slot.nameText.color = owned ? Color.white : ColMuted;
                    if (slot.borderImage != null) slot.borderImage.color = eq ? ColToxic : ColInk;
                    if (slot.checkBadge != null) slot.checkBadge.SetActive(eq);
                    if (slot.equippedTag != null) slot.equippedTag.SetActive(eq);
                    if (slot.equipButtonObj != null) slot.equipButtonObj.SetActive(owned && !eq);
                    if (slot.priceChip != null) slot.priceChip.SetActive(!owned);
                    if (slot.priceText != null && !owned)
                        slot.priceText.text = i == 1 ? "DAY 7" : uiManager.GetGunPrice(i).ToString("N0").Replace(',', '.');
                }
            }
            int totalOwnedGuns = 0;
            for (int g = 0; g < WeaponCatalog.Count; g++) if (uiManager.IsGunOwned(g)) totalOwnedGuns++;
            if (collectionGunsCountText != null) collectionGunsCountText.text = $"{totalOwnedGuns} / {WeaponCatalog.Count}";

            if (statStarsText != null) statStarsText.text = $"{stars} / 15";
            if (statMissionsText != null) statMissionsText.text = $"{cleared} / 5";
            if (statKillsText != null) statKillsText.text = uiManager.TotalZombiesKilled.ToString();
            if (statCashText != null) statCashText.text = uiManager.TotalCashEarned.ToString();
            if (statTimeText != null)
            {
                int totalSec = Mathf.FloorToInt(uiManager.TotalPlaySeconds);
                statTimeText.text = totalSec >= 60 ? $"{totalSec / 60}m {totalSec % 60:00}s" : $"{totalSec}s";
            }
        }

        private void RefreshBgPicker()
        {
            int[] reqStars = GameGuideCatalog.ProfileBgStarsRequired;
            if (uiManager == null || bgOptions == null) return;
            int stars = uiManager.TotalStarsEarned;
            if (bgPickerStarsText != null) bgPickerStarsText.text = $"{stars} / 15";
            for (int i = 0; i < bgOptions.Length && i < reqStars.Length; i++)
            {
                var opt = bgOptions[i];
                if (opt == null) continue;
                int need = reqStars[i];
                bool locked = stars < need;
                bool sel = i == _pendingBgIndex;
                if (opt.borderImage != null) opt.borderImage.color = sel ? ColGold : ColInk;
                if (opt.selectedTag != null) opt.selectedTag.SetActive(sel);
                if (opt.lockedOverlay != null) opt.lockedOverlay.SetActive(locked);
                if (opt.nameText != null) opt.nameText.color = locked ? ColMuted : Color.white;
                if (opt.needText != null)
                {
                    opt.needText.text = need == 0 ? Tr("FREE") : need.ToString();
                    opt.needText.color = need == 0 ? ColGreen : (locked ? ColDanger : ColGold);
                }
                if (opt.needStarIcon != null)
                {
                    opt.needStarIcon.gameObject.SetActive(need > 0);
                    if (need > 0) opt.needStarIcon.sprite = locked ? starEmptySprite : starFilledSprite;
                }
            }
        }

        private void RefreshProfileAbout()
        {
            TeamMemberProfile[] members = GameGuideCatalog.TeamMembers;
            int idx = Mathf.Clamp(_selectedMemberIndex, 0, members.Length - 1);
            TeamMemberProfile member = members[idx];

            if (teamMemberCards != null)
            {
                for (int i = 0; i < teamMemberCards.Length; i++)
                {
                    if (teamMemberCards[i] == null) continue;
                    bool sel = i == idx;
                    if (teamMemberCards[i].borderImage != null) teamMemberCards[i].borderImage.color = sel ? ColGold : ColInk;
                    if (teamMemberCards[i].pointerTriangle != null) teamMemberCards[i].pointerTriangle.SetActive(sel);
                }
            }
            if (memberIndexText != null) memberIndexText.text = $"{idx + 1} / {members.Length}";
            if (memberFullNameText != null) memberFullNameText.text = member.FullName;
            if (memberDetailPhotoImage != null && memberPhotoSprites != null && idx < memberPhotoSprites.Length && memberPhotoSprites[idx] != null)
                memberDetailPhotoImage.sprite = memberPhotoSprites[idx];

            if (memberRoleTagObjs != null)
            {
                for (int i = 0; i < memberRoleTagObjs.Length; i++)
                {
                    bool show = i < member.Roles.Length;
                    if (memberRoleTagObjs[i] != null) memberRoleTagObjs[i].SetActive(show);
                    if (!show) continue;
                    Color rCol = member.RoleColors[i];
                    if (memberRoleTagTexts != null && i < memberRoleTagTexts.Length && memberRoleTagTexts[i] != null)
                    {
                        memberRoleTagTexts[i].text = Tr(member.Roles[i]);
                        bool isYellow = rCol.r > 0.85f && rCol.g > 0.65f;
                        memberRoleTagTexts[i].color = isYellow ? ColInk : Color.white;
                    }
                    if (memberRoleTagImages != null && i < memberRoleTagImages.Length && memberRoleTagImages[i] != null)
                        memberRoleTagImages[i].color = rCol;
                }
            }

            if (memberJobTexts != null)
            {
                for (int i = 0; i < memberJobTexts.Length; i++)
                {
                    if (memberJobTexts[i] == null) continue;
                    bool has = i < member.Jobdesks.Length && !string.IsNullOrEmpty(member.Jobdesks[i]);
                    if (memberJobTexts[i].transform.parent != null)
                        memberJobTexts[i].transform.parent.gameObject.SetActive(has);
                    if (has) memberJobTexts[i].text = Tr(member.Jobdesks[i]);
                }
            }
        }
    }
}
