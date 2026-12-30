using UnityEngine;
using Outbreak.Systems;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> yang menangani seluruh popup Modal
    /// (Pause, Victory, Defeat, Confirm Buy, Revive countdown, Quit) dan notifikasi singkat (Toast).
    /// </summary>
    public partial class OutbreakUIManager
    {
        /// <summary>Menampilkan popup modal tertentu dan menjeda waktu (Time.timeScale = 0) jika sedang bermain.</summary>
        public void ShowModal(ModalType modalType)
        {
            _activeModal = modalType;
            bool anyModal = modalType != ModalType.None;
            bool tutorial = modalType == ModalType.Tutorial;

            if (anyModal) HideToast();
            if (modalOverlay != null) modalOverlay.SetActive(anyModal && !tutorial);
            if (pauseModal != null) pauseModal.SetActive(modalType == ModalType.Pause);
            if (winModal != null) winModal.SetActive(modalType == ModalType.Win);
            if (loseModal != null) loseModal.SetActive(modalType == ModalType.Lose);
            if (confirmBuyPopup != null) confirmBuyPopup.SetActive(modalType == ModalType.ConfirmBuy);
            if (notEnoughCashPopup != null) notEnoughCashPopup.SetActive(modalType == ModalType.NotEnoughCash);
            if (purchaseSuccessPopup != null) purchaseSuccessPopup.SetActive(modalType == ModalType.PurchaseSuccess);
            if (confirmQuitPopup != null) confirmQuitPopup.SetActive(modalType == ModalType.ConfirmQuit);
            if (unlockSuccessPopup != null) unlockSuccessPopup.SetActive(modalType == ModalType.UnlockSuccess);
            if (revivePopup != null) revivePopup.SetActive(modalType == ModalType.Revive);
            if (quitGamePopup != null) quitGamePopup.SetActive(modalType == ModalType.QuitGame);
            if (tutorialOverlay != null) tutorialOverlay.gameObject.SetActive(tutorial);
            SetHudCenterVisible(!anyModal || tutorial);

            if (Application.isPlaying)
                Time.timeScale = (anyModal && _activeScreen == ScreenType.GameplayHUD) ? 0f : 1f;
        }

        /// <summary>Menutup semua popup modal yang sedang terbuka dan mengembalikan Time.timeScale ke normal.</summary>
        public void CloseModal()
        {
            _activeModal = ModalType.None;
            _pendingGunPurchase = -1;
            _pendingHeroPurchase = -1;
            if (modalOverlay != null) modalOverlay.SetActive(false);
            if (pauseModal != null) pauseModal.SetActive(false);
            if (winModal != null) winModal.SetActive(false);
            if (loseModal != null) loseModal.SetActive(false);
            if (confirmBuyPopup != null) confirmBuyPopup.SetActive(false);
            if (notEnoughCashPopup != null) notEnoughCashPopup.SetActive(false);
            if (purchaseSuccessPopup != null) purchaseSuccessPopup.SetActive(false);
            if (confirmQuitPopup != null) confirmQuitPopup.SetActive(false);
            if (unlockSuccessPopup != null) unlockSuccessPopup.SetActive(false);
            if (revivePopup != null) revivePopup.SetActive(false);
            if (quitGamePopup != null) quitGamePopup.SetActive(false);

            bool keepTrainingHud = _activeScreen == ScreenType.GameplayHUD
                && GameplayController() != null && GameplayController().IsTrainingMode;
            if (tutorialOverlay != null) tutorialOverlay.gameObject.SetActive(keepTrainingHud);
            SetHudCenterVisible(true);

            if (Application.isPlaying) Time.timeScale = 1f;
        }

        private void SetHudCenterVisible(bool visible)
        {
            if (hudObjectivePanel != null) hudObjectivePanel.SetActive(visible);
            if (hudTimerPill != null) hudTimerPill.SetActive(visible);
        }

        public void OpenPauseModal() { PlayClickSFX(); ShowModal(ModalType.Pause); }
        public void OpenWinModal() { PlayWinSFX(); ShowModal(ModalType.Win); }
        public void OpenLoseModal() { PlayLoseSFX(); ShowModal(ModalType.Lose); }
        public void OpenConfirmQuitPopup() { PlayClickSFX(); ShowModal(ModalType.ConfirmQuit); }
        public void PopupGoToTopUp() { PlayClickSFX(); CloseModal(); NavToTopUp(); }
        public void OpenQuitGamePopup() { PlayClickSFX(); ShowModal(ModalType.QuitGame); }
        public void ResumeGame() { PlayClickSFX(); CloseModal(); }

        public void ConfirmQuitToMainMenu()
        {
            PlayClickSFX();
            var ctrl = GameplayController();
            if (ctrl != null && ctrl.IsTrainingMode) ctrl.StopTutorialTraining();
            if (tutorialOverlay != null) tutorialOverlay.HideAll();
            CloseModal();
            NavToMainMenu();
        }

        public void QuitGame()
        {
            PlayClickSFX();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void OpenRevivePopup()
        {
            _reviveTimer = reviveSeconds;
            if (reviveHaveText != null) reviveHaveText.text = TrF("YOU HAVE  x{0}", _inventory.OwnedRevives);
            UpdateReviveCountdown();
            ShowModal(ModalType.Revive);
        }

        private void UpdateReviveCountdown()
        {
            _reviveTimer -= Time.unscaledDeltaTime;
            SetTextArray(reviveCountdownTexts, Mathf.Max(0, Mathf.CeilToInt(_reviveTimer)).ToString());
            if (reviveRingImage != null) reviveRingImage.fillAmount = Mathf.Clamp01(_reviveTimer / Mathf.Max(0.01f, reviveSeconds));
            if (_activeModal == ModalType.Revive && _reviveTimer <= 0f) ReviveGiveUp();
        }

        public void ReviveAccept()
        {
            PlayClickSFX();
            CloseModal();
            GameplayController()?.AcceptRevive();
        }

        public void ReviveGiveUp()
        {
            PlayClickSFX();
            CloseModal();
            GameplayController()?.DeclineRevive();
        }

        public void RetryGame()
        {
            PlayClickSFX();
            var ctrl = GameplayController();
            bool wasTraining = ctrl != null && ctrl.IsTrainingMode;
            CloseModal();
            ShowScreen(ScreenType.GameplayHUD);
            if (wasTraining)
            {
                ctrl.StartTutorialTraining();
                if (tutorialOverlay != null) tutorialOverlay.ShowTrainingHud();
            }
            else if (ctrl != null)
            {
                ctrl.StartMission();
            }
        }

        public void NextLevel()
        {
            PlayClickSFX();
            CloseModal();
            if (_progression.SelectedMission < MissionProgressionManager.TotalMissions)
            {
                int next = _progression.SelectedMission + 1;
                _progression.UnlockUpTo(next);
                maxUnlockedMission = _progression.MaxUnlockedMission;
                SelectMission(next);
            }
            ShowScreen(ScreenType.MissionLoading);
        }

        // ==================== NOTIFIKASI TOAST ====================

        /// <summary>Menampilkan notifikasi singkat di layar selama beberapa detik.</summary>
        public void ShowToast(ToastKind kind, string title, string line, float y = 240f)
        {
            if (!Application.isPlaying || toastRoot == null) return;

            Color circle;
            switch (kind)
            {
                case ToastKind.Success: circle = new Color(0.353f, 0.627f, 0f, 1f); break;
                case ToastKind.Warning: circle = new Color(0.949f, 0.761f, 0f, 1f); break;
                case ToastKind.Danger: circle = new Color(0.702f, 0f, 0f, 1f); break;
                default: circle = new Color(0.416f, 0.416f, 0.439f, 1f); break;
            }
            if (toastCircle != null) toastCircle.color = circle;
            if (toastCheck != null) toastCheck.SetActive(kind == ToastKind.Success);
            if (toastGlyph != null)
            {
                toastGlyph.gameObject.SetActive(kind != ToastKind.Success);
                toastGlyph.text = kind == ToastKind.Info ? "i" : "!";
                toastGlyph.color = kind == ToastKind.Warning ? new Color(0.043f, 0.043f, 0.043f, 1f) : Color.white;
            }
            SetTextArray(toastTitleTexts, title);
            if (toastLineText != null) toastLineText.text = line;

            toastRoot.anchoredPosition = new Vector2(toastRoot.anchoredPosition.x, -(y + toastRoot.sizeDelta.y * 0.5f));
            toastRoot.gameObject.SetActive(true);
            _toastTimer = toastSeconds;
        }

        private void UpdateToast()
        {
            if (_toastTimer <= 0f) return;
            _toastTimer -= Time.unscaledDeltaTime;
            if (_toastTimer <= 0f) HideToast();
        }

        private void HideToast()
        {
            _toastTimer = 0f;
            if (toastRoot != null) toastRoot.gameObject.SetActive(false);
        }
    }
}
