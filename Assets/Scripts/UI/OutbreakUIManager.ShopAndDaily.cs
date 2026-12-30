using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> yang menangani tampilan Toko (Shop),
    /// popup konfirmasi transaksi, Hadiah Harian 7 Hari (Daily Reward),
    /// serta meneruskan mutasi aset ke <see cref="Outbreak.Systems.PlayerInventory"/> dan <see cref="Outbreak.Systems.DailyRewardManager"/>.
    /// </summary>
    public partial class OutbreakUIManager
    {
        // ==================== BRIDGE EKONOMI & INVENTARIS ====================

        public void AddCash(int amount)
        {
            _inventory.AddCash(amount);
            UpdateMoneyDisplay();
            RefreshShopUI();
            if (menuV13 != null) menuV13.RefreshAll();
            PlayClickSFX();
        }

        public void ShowTopUpUnavailable()
        {
            PlayClickSFX();
            OpenPurchaseSuccessPopup(Tr("COMING SOON"), topUpArtSprite, "TOP UP", Tr("Payments aren't available in this test version."), true);
        }

        public bool ConsumeMedkit() => _inventory.TryConsumeMedkit();
        public int ConsumeReserveAmmo(int requested) => _inventory.ConsumeReserveAmmo(requested);
        public void EnsureStarterAmmoForMission(int starterAmount = 30) => _inventory.EnsureStarterAmmo(starterAmount);
        public void RefundUnusedMagAmmo(int unusedMagBullets) => _inventory.RefundUnusedMagAmmo(unusedMagBullets);
        public bool ConsumeRevive() => _inventory.TryConsumeRevive();
        public bool OpenAmmoBox() => _inventory.TryOpenAmmoBox();

        private void UpdateMoneyDisplay()
        {
            SetTextArray(moneyTexts, _inventory.Cash.ToString());
        }

        // ==================== TAMPILAN TOKO (SHOP) ====================

        public void SelectShopItem0() => SelectShopItem(0);
        public void SelectShopItem1() => SelectShopItem(1);
        public void SelectShopItem2() => SelectShopItem(2);
        public void SelectShopItem3() => SelectShopItem(3);
        public void SelectShopItem4() => SelectShopItem(4);
        public void SelectShopItem5() => SelectShopItem(5);

        public void SelectShopItem(int idx)
        {
            _selectedShopIndex = Mathf.Clamp(idx, 0, shopCards != null ? Mathf.Max(0, shopCards.Length - 1) : 0);
            _shopQuantity = 1;
            PlayClickSFX();
            RefreshShopUI();
        }

        public void BuyShopCard0() => QuickBuyShopCard(0);
        public void BuyShopCard1() => QuickBuyShopCard(1);
        public void BuyShopCard2() => QuickBuyShopCard(2);
        public void BuyShopCard3() => QuickBuyShopCard(3);
        public void BuyShopCard4() => QuickBuyShopCard(4);
        public void BuyShopCard5() => QuickBuyShopCard(5);

        private void QuickBuyShopCard(int idx)
        {
            _selectedShopIndex = idx;
            _shopQuantity = 1;
            BuySelectedShopItem();
        }

        public void ShopQtyMinus()
        {
            _shopQuantity = Mathf.Max(1, _shopQuantity - 1);
            PlayClickSFX();
            RefreshShopUI();
        }

        public void ShopQtyPlus()
        {
            _shopQuantity = Mathf.Min(9, _shopQuantity + 1);
            PlayClickSFX();
            RefreshShopUI();
        }

        public void BuySelectedShopItem()
        {
            if (shopCards == null || _selectedShopIndex < 0 || _selectedShopIndex >= shopCards.Length) return;
            ShopCardUI item = shopCards[_selectedShopIndex];
            if (item == null) return;

            int totalCost = item.unitPrice * _shopQuantity;
            if (_inventory.Cash < totalCost)
            {
                PlayErrorSFX();
                RefreshShopUI();
                OpenNotEnoughCashPopup(totalCost);
                return;
            }

            PlayClickSFX();
            OpenConfirmBuyPopup(item, _shopQuantity, totalCost);
        }

        private void OpenConfirmBuyPopup(ShopCardUI item, int qty, int totalCost)
        {
            _pendingGunPurchase = -1;
            SetPopupArt(confirmBuyArtImage, item.artSprite, false);
            SetTextArray(confirmBuyNameTexts, Tr(item.itemName));
            if (confirmBuySubText != null)
            {
                int totalUnits = item.rewardAmount * qty;
                confirmBuySubText.text = item.rewardKind == 1 ? $"+{totalUnits} AMMO" : $"x{totalUnits}  •  {Tr(item.effectText)}";
            }
            SetTextArray(confirmBuyPriceTexts, totalCost.ToString());
            ShowModal(ModalType.ConfirmBuy);
        }

        private void OpenNotEnoughCashPopup(int totalCost)
        {
            int cash = _inventory.Cash;
            int needed = Mathf.Max(1, totalCost - cash);
            if (notEnoughMsgText != null) notEnoughMsgText.text = TrF("You need {0} more cash for this item.", needed);
            if (notEnoughYourCashText != null) notEnoughYourCashText.text = TrF("YOUR CASH  {0}", cash);
            if (notEnoughPriceText != null) notEnoughPriceText.text = TrF("PRICE  {0}", totalCost);

            if (notEnoughSegImages != null && notEnoughSegImages.Length > 0)
            {
                int n = notEnoughSegImages.Length;
                int litCount = Mathf.Clamp(Mathf.RoundToInt((cash / (float)Mathf.Max(1, totalCost)) * n), 0, n);
                Color goldCol = new Color(1f, 0.824f, 0.102f, 1f);
                Color emptyCol = new Color(0.2f, 0.2f, 0.216f, 1f);
                for (int i = 0; i < n; i++)
                    if (notEnoughSegImages[i] != null)
                        notEnoughSegImages[i].color = i < litCount ? goldCol : emptyCol;
            }
            ShowModal(ModalType.NotEnoughCash);
        }

        public void ConfirmShopPurchase()
        {
            if (_pendingHeroPurchase >= 0)
            {
                CompleteHeroPurchase(_pendingHeroPurchase);
                return;
            }
            if (_pendingGunPurchase >= 0)
            {
                CompleteGunPurchase(_pendingGunPurchase);
                return;
            }

            if (shopCards == null || _selectedShopIndex < 0 || _selectedShopIndex >= shopCards.Length)
            {
                CloseModal();
                return;
            }
            ShopCardUI item = shopCards[_selectedShopIndex];
            if (item == null) { CloseModal(); return; }

            int totalCost = item.unitPrice * _shopQuantity;
            if (!_inventory.TrySpendCash(totalCost))
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(totalCost);
                return;
            }

            int totalGain = item.rewardAmount * _shopQuantity;
            if (item.rewardKind == 0) _inventory.AddMedkits(totalGain);
            else if (item.rewardKind == 1) _inventory.AddAmmoBoxes(totalGain / AmmoBoxRounds);
            else if (item.rewardKind == 2) _inventory.AddRevives(totalGain);

            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshShopUI();

            string gainedLabel = item.rewardKind == 1 ? $"+{totalGain} AMMO" : $"{Tr(item.itemName)} x{totalGain}";
            OpenPurchaseSuccessPopup(Tr("PURCHASED!"), item.artSprite, gainedLabel, Tr("was added to your items."));
        }

        public void OpenPurchaseSuccessPopup(string headerTitle, Sprite itemSprite, string itemTitle, string subLine, bool fitArt = false)
        {
            SetTextArray(purchaseSuccessTitleTexts, headerTitle);
            SetPopupArt(purchaseSuccessArtImage, itemSprite, fitArt);
            SetTextArray(purchaseSuccessItemTexts, itemTitle);
            if (purchaseSuccessSubText != null) purchaseSuccessSubText.text = subLine;
            ShowModal(ModalType.PurchaseSuccess);
        }

        private static void SetPopupArt(Image img, Sprite sprite, bool fit)
        {
            if (img == null || sprite == null) return;
            img.sprite = sprite;
            img.preserveAspect = fit;
        }

        public static void FitArt(Image img, Sprite sprite, float maxW, float maxH)
        {
            if (img == null || sprite == null) return;
            float k = Mathf.Min(maxW / sprite.rect.width, maxH / sprite.rect.height);
            img.sprite = sprite;
            img.rectTransform.sizeDelta = new Vector2(sprite.rect.width * k, sprite.rect.height * k);
        }

        private static string FormatCash(int amount) => amount.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');

        private static void SetStatFill(Image fill, float value, float max)
        {
            if (fill == null) return;
            int lit = Mathf.Clamp(Mathf.RoundToInt(value / Mathf.Max(0.01f, max) * StatBarSegments), value > 0f ? 1 : 0, StatBarSegments);
            fill.fillAmount = lit >= StatBarSegments ? 1f : (StatBarSegmentStart + lit * StatBarSegmentStep) / StatBarWidth;
        }

        public void RefreshShopUI()
        {
            if (shopCards == null || shopCards.Length == 0) return;

            int cash = _inventory.Cash;
            Color whiteCol = Color.white;
            Color brokeCol = new Color(1f, 0.416f, 0.416f, 1f);

            for (int i = 0; i < shopCards.Length; i++)
            {
                ShopCardUI c = shopCards[i];
                if (c == null) continue;
                bool isSel = i == _selectedShopIndex;
                bool canAfford = cash >= c.unitPrice;

                if (c.selectedBorder != null) c.selectedBorder.SetActive(isSel);
                if (c.notEnoughCashLabel != null) c.notEnoughCashLabel.SetActive(!canAfford);
                if (c.glowImage != null)
                {
                    Sprite gSp = isSel ? c.yellowGlowSprite : c.redGlowSprite;
                    if (gSp != null) c.glowImage.sprite = gSp;
                }
                if (c.priceButtonImage != null)
                {
                    Sprite bSp = canAfford ? c.greenBtnSprite : c.darkBtnSprite;
                    if (bSp != null) c.priceButtonImage.sprite = bSp;
                }
                if (c.priceTexts != null)
                {
                    foreach (var pt in c.priceTexts)
                    {
                        if (pt == null) continue;
                        pt.text = c.unitPrice.ToString();
                        if (!pt.name.EndsWith("_Shadow")) pt.color = canAfford ? whiteCol : brokeCol;
                    }
                }
            }

            ShopCardUI sel = shopCards[Mathf.Clamp(_selectedShopIndex, 0, shopCards.Length - 1)];
            if (sel == null) return;

            SetTextArray(shopDetailTitleTexts, Tr(sel.itemName));
            if (shopDetailArtImage != null && sel.artSprite != null)
            {
                shopDetailArtImage.sprite = sel.artSprite;
                shopDetailArtImage.rectTransform.sizeDelta = new Vector2(sel.artSprite.rect.width, sel.artSprite.rect.height) * 1.25f;
            }
            if (shopDetailDesc1Text != null) shopDetailDesc1Text.text = Tr(sel.descLine1);
            if (shopDetailDesc2Text != null) shopDetailDesc2Text.text = Tr(sel.descLine2);
            SetTextArray(shopDetailEffectTexts, Tr(sel.effectText));

            int ownedCount = sel.rewardKind == 0 ? _inventory.OwnedMedkits : (sel.rewardKind == 1 ? _inventory.OwnedAmmoBoxes : _inventory.OwnedRevives);
            SetTextArray(shopDetailOwnedTexts, $"x{ownedCount}");
            if (shopDetailQtyText != null) shopDetailQtyText.text = _shopQuantity.ToString();

            int totalBuyCost = sel.unitPrice * _shopQuantity;
            bool canAffordTotal = cash >= totalBuyCost;
            SetTextArray(shopDetailBuyPriceTexts, totalBuyCost.ToString());
            if (shopDetailBuyBtnImage != null)
            {
                Sprite buySp = canAffordTotal ? shopGreenBtnSprite : shopDarkBtnSprite;
                if (buySp != null) shopDetailBuyBtnImage.sprite = buySp;
            }
        }

        // ==================== HADIAH HARIAN (DAILY REWARD) ====================

        private void UpdateDailyCountdown()
        {
            if (dailyCountdownTexts == null || dailyCountdownTexts.Length == 0) return;
            SetTextArray(dailyCountdownTexts, _dailyReward.FormatCountdownLabel(dailyTestMode));
        }

        public void ClaimDailyReward()
        {
            if (dailyCards == null || dailyCards.Length == 0) return;

            if (dailyTestMode && _dailyReward.IsCycleComplete)
            {
                _dailyReward.RestartCycleForTestMode();
                PlayClickSFX();
                RefreshDailyUI();
                return;
            }

            _dailyReward.RollCycleIfNeeded(dailyTestMode);
            if (!_dailyReward.CanClaimNow(dailyTestMode))
            {
                PlayErrorSFX();
                return;
            }

            int dayIdx = Mathf.Clamp(_dailyReward.CurrentDay - 1, 0, dailyCards.Length - 1);
            DailyCardUI todayCard = dailyCards[dayIdx];
            if (todayCard != null)
            {
                if (todayCard.rewardKind == 0) _inventory.AddCash(todayCard.rewardAmount);
                else if (todayCard.rewardKind == 1) _inventory.AddMedkits(todayCard.rewardAmount);
                else if (todayCard.rewardKind == 2) _inventory.AddAmmoBoxes(todayCard.rewardAmount / AmmoBoxRounds);
                else if (todayCard.rewardKind == 3)
                {
                    _inventory.UnlockHero(3); // VEX (Bio-Hazard Specialist + HAZMAT Bio-Rifle)
                    _inventory.AddCash(300);
                    _inventory.AddRevives(1);
                }
            }

            _dailyReward.MarkClaimedToday();
            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshDailyUI();
            RefreshShopUI();
            RefreshHeroesUI();
            RefreshGunsUI();

            if (todayCard != null)
            {
                string rTitle = todayCard.dayNumber == 7 ? Tr("VEX (HAZMAT) + 300 CASH + 1 REVIVE") : $"{Tr(todayCard.amountLabel)} {Tr(todayCard.subLabel)}";
                string rSub = todayCard.dayNumber == 7 ? Tr("Select & upgrade VEX in HEROES. Cash & revive added.") : TrF("Day {0} reward added to your account.", todayCard.dayNumber);
                Sprite popupArt = todayCard.dayNumber == 7 ? GetHeroArtSprite(3) ?? todayCard.artSprite : todayCard.artSprite;
                OpenPurchaseSuccessPopup(Tr("REWARD CLAIMED!"), popupArt, rTitle, rSub, fitArt: true);
            }
        }

        public void RefreshDailyUI()
        {
            if (dailyCards == null || dailyCards.Length == 0) return;

            _dailyReward.RollCycleIfNeeded(dailyTestMode);
            bool canClaim = _dailyReward.CanClaimNow(dailyTestMode);
            _dailyClaimableShown = canClaim;

            int curDay = _dailyReward.CurrentDay;
            SetTextArray(dailyStreakDayTexts, TrF("DAY {0}", _dailyReward.GetHighlightedDay(dailyTestMode)));
            if (dailyStreakCountText != null)
                dailyStreakCountText.text = TrF("STREAK  {0} / 7", _dailyReward.ClaimedDaysCount);

            if (dailyStreakSegImages != null)
            {
                Color litCol = new Color(0.95f, 0.76f, 0f, 1f);
                Color dimCol = new Color(0.15f, 0.15f, 0.17f, 1f);
                for (int i = 0; i < dailyStreakSegImages.Length; i++)
                {
                    if (dailyStreakSegImages[i] == null) continue;
                    bool lit = i < curDay - 1;
                    Sprite sp = lit ? dailySegOnSprite : dailySegOffSprite;
                    if (sp != null) dailyStreakSegImages[i].sprite = sp;
                    else dailyStreakSegImages[i].color = lit ? litCol : dimCol;
                }
            }

            Color inkCol = new Color(0.043f, 0.043f, 0.043f, 1f);
            Color goldCol = new Color(1f, 0.824f, 0.102f, 1f);
            Color claimedGray = new Color(0.55f, 0.55f, 0.56f, 1f);

            for (int i = 0; i < dailyCards.Length; i++)
            {
                DailyCardUI dc = dailyCards[i];
                if (dc == null) continue;
                int d = dc.dayNumber;
                bool isClaimed = d < curDay;
                bool isToday = canClaim && d == curDay;
                bool isBonus = d == 7;

                if (dc.claimedOverlay != null) dc.claimedOverlay.SetActive(isClaimed);
                if (dc.todayBorder != null) dc.todayBorder.SetActive(isToday);
                if (dc.todayBadge != null) dc.todayBadge.SetActive(isToday);

                if (dc.headImage != null)
                {
                    Sprite hSp = isClaimed ? dc.headClaimedSprite : (isToday ? dc.headTodaySprite : (isBonus ? dc.headBonusSprite : dc.headUpcomingSprite));
                    if (hSp != null) dc.headImage.sprite = hSp;
                }
                if (dc.dayTitleTexts != null)
                {
                    bool darkTitle = !isClaimed && (isToday || isBonus);
                    foreach (var dt in dc.dayTitleTexts)
                    {
                        if (dt == null) continue;
                        if (dt.name.EndsWith("_Shadow")) dt.gameObject.SetActive(!darkTitle);
                        else dt.color = darkTitle ? inkCol : Color.white;
                    }
                }
                if (dc.amountTexts != null)
                {
                    foreach (var at in dc.amountTexts)
                    {
                        if (at == null || at.name.EndsWith("_Shadow")) continue;
                        at.color = isClaimed ? claimedGray : goldCol;
                    }
                }
            }

            if (dailyClaimButton != null)
            {
                string label = _dailyReward.IsCycleComplete ? Tr("ALL 7 DAYS CLAIMED!")
                    : (!canClaim ? Tr("COME BACK TOMORROW")
                    : (curDay == 7 ? Tr("OPEN MYSTERY CHEST") : TrF("CLAIM DAY {0}", curDay)));
                dailyClaimButton.SetText(label);
                var claimBtn = dailyClaimButton.GetComponent<Button>();
                if (claimBtn != null) claimBtn.interactable = canClaim || (dailyTestMode && _dailyReward.IsCycleComplete);
            }

            if (dailyBottomHintText != null)
            {
                if (_dailyReward.IsCycleComplete)
                    dailyBottomHintText.text = dailyTestMode ? Tr("Test mode: click to restart the 7-day cycle.") : Tr("All 7 days claimed! A new cycle starts tomorrow.");
                else if (canClaim)
                    dailyBottomHintText.text = curDay == 7 ? Tr("Day 7 Bonus Chest unlocks exclusive Hero VEX (HAZMAT)!") : TrF("Day {0} reward is ready to claim!", curDay);
                else
                    dailyBottomHintText.text = TrF("Come back tomorrow for Day {0}", curDay);
            }

            if (mainMenuDailyAlertBadge != null) mainMenuDailyAlertBadge.SetActive(canClaim);
            if (mainMenuV9 != null && mainMenuV9.barDailyAlertBadge != null) mainMenuV9.barDailyAlertBadge.SetActive(canClaim);
            if (menuV13 != null) menuV13.RefreshAll();

            UpdateDailyCountdown();
        }
    }
}
