using System.Collections;
using UnityEngine;
using Outbreak.Core;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Presenter Tab 2 (OUTBREAK GRID Bo3) &amp; Tab 3 (EVENT SHOP)]
    /// Menangani giliran pemain &amp; Zombie AI pada duel papan 3x3 Best-of-3 serta penukaran Event Token
    /// di Event Shop untuk 6 penawaran hadiah eksklusif.
    /// </summary>
    public sealed partial class OutbreakEventsController
    {
        // ==================== TAB 2: OUTBREAK GRID (Bo3) ====================
        public void OnGridCell0() => HandleGridCellClick(0);
        public void OnGridCell1() => HandleGridCellClick(1);
        public void OnGridCell2() => HandleGridCellClick(2);
        public void OnGridCell3() => HandleGridCellClick(3);
        public void OnGridCell4() => HandleGridCellClick(4);
        public void OnGridCell5() => HandleGridCellClick(5);
        public void OnGridCell6() => HandleGridCellClick(6);
        public void OnGridCell7() => HandleGridCellClick(7);
        public void OnGridCell8() => HandleGridCellClick(8);

        public void OnGridNewMatchClicked()
        {
            uiManager?.PlayClickSFX();
            if (_gridAiRoutine != null) { StopCoroutine(_gridAiRoutine); _gridAiRoutine = null; }
            _gridGame.StartGame();
            RefreshGridView();
        }

        private void HandleGridCellClick(int cellIdx)
        {
            if (!_gridGame.TryPlayerMove(cellIdx, out GridRoundOutcome outcome))
            {
                uiManager?.PlayErrorSFX();
                return;
            }
            uiManager?.PlayClickSFX();
            RefreshGridView();

            if (outcome == GridRoundOutcome.Ongoing)
            {
                if (_gridAiRoutine != null) StopCoroutine(_gridAiRoutine);
                _gridAiRoutine = StartCoroutine(GridAiTurnRoutine());
            }
            else if (outcome == GridRoundOutcome.SurvivorWonRound || outcome == GridRoundOutcome.ZombieWonRound || outcome == GridRoundOutcome.Draw)
            {
                if (_gridAiRoutine != null) StopCoroutine(_gridAiRoutine);
                _gridAiRoutine = StartCoroutine(GridNextRoundRoutine());
            }
        }

        private IEnumerator GridAiTurnRoutine()
        {
            yield return new WaitForSecondsRealtime(0.42f);
            GridRoundOutcome outcome = _gridGame.ExecuteAiMove();
            uiManager?.PlayZombieAttackSFX();
            RefreshGridView();
            _gridAiRoutine = null;

            if (outcome == GridRoundOutcome.ZombieWonRound || outcome == GridRoundOutcome.Draw)
                _gridAiRoutine = StartCoroutine(GridNextRoundRoutine());
            else if (outcome == GridRoundOutcome.ZombieWonMatch)
                uiManager?.PlayLoseSFX();
        }

        private IEnumerator GridNextRoundRoutine()
        {
            yield return new WaitForSecondsRealtime(1.1f);
            _gridGame.StartNextRound();
            RefreshGridView();
            _gridAiRoutine = null;
        }

        private void RefreshGridView()
        {
            if (gridSurvivorScoreText != null) gridSurvivorScoreText.text = _gridGame.SurvivorWins.ToString();
            if (gridAiScoreText != null) gridAiScoreText.text = _gridGame.AiWins.ToString();
            if (gridStatusText != null) gridStatusText.text = Tr(_gridGame.StatusMessage);

            bool wonMatch = _gridGame.LastOutcome == GridRoundOutcome.SurvivorWonMatch;
            bool lostMatch = _gridGame.LastOutcome == GridRoundOutcome.ZombieWonMatch;
            if (gridStatusBg != null)
                gridStatusBg.color = wonMatch ? new Color(0.086f, 0.22f, 0.07f, 1f) : (lostMatch ? new Color(0.24f, 0.08f, 0.09f, 1f) : new Color(0.055f, 0.063f, 0.078f, 1f));
            if (gridStatusBorder != null)
                gridStatusBorder.color = wonMatch ? ColGreen : (lostMatch ? ColRed : ColCellBorderIdle);
            if (gridStatusText != null)
                gridStatusText.color = wonMatch ? ColGreenBright : (lostMatch ? new Color(1f, 0.55f, 0.55f, 1f) : ColGold);

            if (gridCellBgImages != null)
            {
                for (int i = 0; i < 9 && i < gridCellBgImages.Length; i++)
                {
                    GridMark mark = _gridGame.GetCell(i);
                    bool winCell = _gridGame.IsWinningCell(i);
                    if (gridCellBgImages[i] != null) gridCellBgImages[i].color = winCell ? ColWinCellBg : ColCellIdle;
                    if (gridCellBorderImages != null && i < gridCellBorderImages.Length && gridCellBorderImages[i] != null)
                        gridCellBorderImages[i].color = winCell ? ColGold : ColCellBorderIdle;
                    if (gridCellArtImages != null && i < gridCellArtImages.Length && gridCellArtImages[i] != null)
                    {
                        gridCellArtImages[i].enabled = (mark != GridMark.Empty);
                        if (mark == GridMark.Survivor && survivorHelmetSprite != null) gridCellArtImages[i].sprite = survivorHelmetSprite;
                        else if (mark == GridMark.ZombieAi && walkerSprite != null) gridCellArtImages[i].sprite = walkerSprite;
                    }
                }
            }
        }

        // ==================== TAB 3: EVENT SHOP ====================
        public void BuyEventOffer0() => HandleBuyOffer(0);
        public void BuyEventOffer1() => HandleBuyOffer(1);
        public void BuyEventOffer2() => HandleBuyOffer(2);
        public void BuyEventOffer3() => HandleBuyOffer(3);
        public void BuyEventOffer4() => HandleBuyOffer(4);
        public void BuyEventOffer5() => HandleBuyOffer(5);

        private void HandleBuyOffer(int idx)
        {
            _selectedShopOffer = idx;
            uiManager?.TryBuyEventOffer(idx, out _);
            RefreshHeaderAndSidebar();
            RefreshEventShopView();
        }

        private void RefreshEventShopView()
        {
            if (shopOfferCards == null) return;
            for (int i = 0; i < shopOfferCards.Length && i < EventShopCatalog.Count; i++)
            {
                var card = shopOfferCards[i];
                if (card == null) continue;

                EventShopOffer offer = EventShopCatalog.Get(i);
                bool sel = (i == _selectedShopOffer);
                bool canBuy = uiManager != null && uiManager.CanAffordEventOffer(i);

                if (card.selectedBorder != null) card.selectedBorder.SetActive(sel);
                if (card.topAccent != null) card.topAccent.gameObject.SetActive(!sel);
                if (card.buyBtnImage != null) card.buyBtnImage.sprite = canBuy ? btnGreenSprite : btnDarkSprite;
                if (card.costText != null)
                {
                    card.costText.text = offer.TokenCost == 1 ? $"1 {Tr("TOKEN")}" : $"{offer.TokenCost} {Tr("TOKENS")}";
                    card.costText.color = canBuy ? Color.white : ColGold;
                }
                if (card.subText != null && uiManager != null)
                {
                    if (offer.Kind == EventOfferKind.HeroContractLuna && uiManager.IsHeroOwned(4))
                        card.subText.text = Tr("OWNED  •  Convert to +$1.600 Cash");
                    else if (offer.Kind == EventOfferKind.HeroContractNova && uiManager.IsHeroOwned(5))
                        card.subText.text = Tr("OWNED  •  Convert to +$2.200 Cash");
                    else
                        card.subText.text = Tr(offer.Subtitle);
                }
            }
        }
    }
}
