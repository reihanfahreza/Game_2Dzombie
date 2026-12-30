using UnityEngine;
using UnityEngine.UI;
using Outbreak.Systems;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> yang menangani layar Settings
    /// (Suara, Musik, Volume 10 segmen, HD Graphic, Fullscreen, Bahasa EN/ID/中文)
    /// serta meneruskan perintah pemutaran suara ke <see cref="GameAudioService"/>.
    /// </summary>
    public partial class OutbreakUIManager
    {
        private static readonly string[] Languages = { "ENGLISH", "INDONESIA", "中文" };

        private void InitializeAudioService()
        {
            _audioService.Initialize(gameObject, new AudioClipBank
            {
                ShootRevolver = shootRevolverClip,
                ShootRifle = shootRifleClip,
                ShootShotgun = shootShotgunClip,
                ShootSmg = shootSmgClip,
                ShootLmg = shootLmgClip,
                Reload = reloadClip,
                AmmoPickup = ammoPickupClip,
                DryFire = dryFireClip,
                HitZombie = hitZombieClip,
                ZombieDeath = zombieDeathClip,
                ZombieAttack = zombieAttackClip,
                PlayerHurt = playerHurtClip,
                Heal = healClip,
                UiClick = uiClickClip,
                Purchase = purchaseClip,
                Win = winClip,
                Lose = loseClip,
                Bgm = bgmClip
            });
        }

        private void BindSettingsListeners()
        {
            if (pauseSoundSwitch != null) pauseSoundSwitch.OnValueChanged += SetSoundOn;
            if (pauseMusicSwitch != null) pauseMusicSwitch.OnValueChanged += SetMusicOn;
            if (settingsHdSwitch != null)
            {
                _hdGraphicOn = settingsHdSwitch.IsOn;
                settingsHdSwitch.OnValueChanged += SetHdGraphicOn;
            }
            if (settingsFullscreenSwitch != null)
            {
                settingsFullscreenSwitch.SetValue(Screen.fullScreen);
                settingsFullscreenSwitch.OnValueChanged += SetFullscreenOn;
            }
        }

        public void SetSoundOn(bool on)
        {
            if (_syncingSwitches) return;
            _syncingSwitches = true;
            _audioService.SetSoundEnabled(on);

            if (pauseSoundSwitch != null && pauseSoundSwitch.IsOn != on) pauseSoundSwitch.SetValue(on);
            Sprite sp = on ? soundOnChipSprite : soundOffChipSprite;
            if (sp != null)
            {
                if (settingsSoundIcon != null) settingsSoundIcon.sprite = sp;
                if (pauseSoundIcon != null) pauseSoundIcon.sprite = sp;
            }

            RefreshSfxVolumeUi();
            if (on) PlayClickSFX();
            _syncingSwitches = false;
        }

        public void SetMusicOn(bool on)
        {
            if (_syncingSwitches) return;
            _syncingSwitches = true;
            _audioService.SetMusicEnabled(on);

            if (pauseMusicSwitch != null && pauseMusicSwitch.IsOn != on) pauseMusicSwitch.SetValue(on);
            RefreshMusicVolumeUi();
            PlayClickSFX();
            _syncingSwitches = false;
        }

        public void SfxVolumeDown() => SetSfxVolume(_audioService.SfxVolumeLevel - 1);
        public void SfxVolumeUp() => SetSfxVolume(_audioService.SfxVolumeLevel + 1);
        public void MusicVolumeDown() => SetMusicVolume(_audioService.MusicVolumeLevel - 1);
        public void MusicVolumeUp() => SetMusicVolume(_audioService.MusicVolumeLevel + 1);

        private void SetSfxVolume(int level)
        {
            _audioService.SetSfxVolumeLevel(level);
            RefreshSfxVolumeUi();
            bool audible = _audioService.SfxVolumeLevel > 0;
            if (audible != _audioService.IsSoundOn) SetSoundOn(audible);
            PlayClickSFX();
        }

        private void SetMusicVolume(int level)
        {
            _audioService.SetMusicVolumeLevel(level);
            RefreshMusicVolumeUi();
            bool audible = _audioService.MusicVolumeLevel > 0;
            if (audible != _audioService.IsMusicOn) SetMusicOn(audible);
            else PlayClickSFX();
        }

        private void RefreshSfxVolumeUi()
        {
            int level = _audioService.SfxVolumeLevel;
            SetVolumeBar(sfxVolumeSegments, level, volumeSegmentOnSprite);
            if (sfxVolumePercentText != null) sfxVolumePercentText.text = $"{level * 10}%";
            RefreshHudMuteIcon();
        }

        private void RefreshMusicVolumeUi()
        {
            int level = _audioService.MusicVolumeLevel;
            Sprite onSp = musicVolumeSegmentOnSprite != null ? musicVolumeSegmentOnSprite : volumeSegmentOnSprite;
            SetVolumeBar(musicVolumeSegments, level, onSp);
            if (musicVolumePercentText != null) musicVolumePercentText.text = $"{level * 10}%";
            RefreshHudMuteIcon();
        }

        private void SetVolumeBar(Image[] segments, int level, Sprite onSprite)
        {
            if (segments == null) return;
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == null) continue;
                Sprite sp = i < level ? onSprite : volumeSegmentOffSprite;
                if (sp != null) segments[i].sprite = sp;
            }
        }

        public void ResetSettingsDefaults()
        {
            _syncingSwitches = true;
            _hdGraphicOn = true;
            _audioService.ResetToDefaults();
            if (settingsFullscreenSwitch != null) settingsFullscreenSwitch.SetValue(true);
            if (settingsHdSwitch != null) settingsHdSwitch.SetValue(true);
            if (pauseSoundSwitch != null) pauseSoundSwitch.SetValue(true);
            if (pauseMusicSwitch != null) pauseMusicSwitch.SetValue(true);
            _syncingSwitches = false;
            ApplySettingsState();
            SetLanguage(GameLanguage.English);
            PlayClickSFX();
        }

        public void ToggleGameplayMute()
        {
            if (_audioService.IsAnyAudioAudible)
            {
                SetSoundOn(false);
                SetMusicOn(false);
            }
            else
            {
                if (_audioService.SfxVolumeLevel == 0) _audioService.SetSfxVolumeLevel(GameAudioService.DefaultSfxVolume);
                if (_audioService.MusicVolumeLevel == 0) _audioService.SetMusicVolumeLevel(GameAudioService.DefaultMusicVolume);
                SetSoundOn(true);
                SetMusicOn(true);
                RefreshSfxVolumeUi();
                RefreshMusicVolumeUi();
                PlayClickSFX();
            }
            RefreshHudMuteIcon();
        }

        private void RefreshHudMuteIcon()
        {
            if (hudMuteIconImage == null) return;
            Sprite sp = _audioService.IsAnyAudioAudible ? hudMuteOnSprite : hudMuteOffSprite;
            if (sp != null) hudMuteIconImage.sprite = sp;
        }

        public void SetHdGraphicOn(bool on)
        {
            _hdGraphicOn = on;
            QualitySettings.antiAliasing = on ? 4 : 0;
            Application.targetFrameRate = on ? 120 : 60;
            PlayClickSFX();
        }

        public void SetFullscreenOn(bool on)
        {
            Screen.fullScreen = on;
            PlayClickSFX();
        }

        public void PrevLanguage()
        {
            SetLanguage((GameLanguage)(((int)Current + Languages.Length - 1) % Languages.Length));
            PlayClickSFX();
        }

        public void NextLanguage()
        {
            SetLanguage((GameLanguage)(((int)Current + 1) % Languages.Length));
            PlayClickSFX();
        }

        public void SetLanguage(GameLanguage language)
        {
            OutbreakLocalization.SetLanguage(language);
            OutbreakLocalization.ApplyTo(transform);
            if (languageLabelText != null) languageLabelText.text = Languages[(int)language];

            UpdateMoneyDisplay();
            SelectMission(_progression.SelectedMission);
            RefreshShopUI();
            RefreshDailyUI();
            RefreshGunsUI();
            RefreshHeroesUI();
            if (menuV13 != null) menuV13.RefreshAll();
            if (tutorialOverlay != null) tutorialOverlay.RefreshLocalizedTexts();
        }

        private void ApplySettingsState()
        {
            SetSoundOn(_audioService.IsSoundOn);
            SetMusicOn(_audioService.IsMusicOn);
            RefreshSfxVolumeUi();
            RefreshMusicVolumeUi();
            QualitySettings.antiAliasing = _hdGraphicOn ? 4 : 0;
        }

        // ==================== BRIDGE SFX KE GameAudioService ====================

        public void PlayShootSFX(int gunIndex) => _audioService.PlayShootSfx(gunIndex);
        public void PlayReloadSFX() => _audioService.PlayReloadSfx();
        public void PlayAmmoPickupSFX() => _audioService.PlayAmmoPickupSfx();
        public void PlayDryFireSFX() => _audioService.PlayDryFireSfx();
        public void PlayHitZombieSFX() => _audioService.PlayHitZombieSfx();
        public void PlayZombieDeathSFX() => _audioService.PlayZombieDeathSfx();
        public void PlayZombieAttackSFX() => _audioService.PlayZombieAttackSfx();
        public void PlayHurtSFX() => _audioService.PlayPlayerHurtSfx();
        public void PlayHealSFX() => _audioService.PlayHealSfx();
        public void PlayClickSFX() => _audioService.PlayClickSfx();
        public void PlayPurchaseSFX() => _audioService.PlayPurchaseSfx();
        public void PlayWinSFX() => _audioService.PlayWinSfx();
        public void PlayLoseSFX() => _audioService.PlayLoseSfx();
        public void PlayErrorSFX() => _audioService.PlayErrorSfx();
    }
}
