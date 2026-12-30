using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Systems
{
    /// <summary>
    /// Kumpulan slot klip audio SFX &amp; BGM yang dipasok dari Inspector ke <see cref="GameAudioService"/>.
    /// </summary>
    public struct AudioClipBank
    {
        public AudioClip ShootRevolver;
        public AudioClip ShootRifle;
        public AudioClip ShootShotgun;
        public AudioClip ShootSmg;
        public AudioClip ShootLmg;
        public AudioClip Reload;
        public AudioClip AmmoPickup;
        public AudioClip DryFire;
        public AudioClip HitZombie;
        public AudioClip ZombieDeath;
        public AudioClip ZombieAttack;
        public AudioClip PlayerHurt;
        public AudioClip Heal;
        public AudioClip UiClick;
        public AudioClip Purchase;
        public AudioClip Win;
        public AudioClip Lose;
        public AudioClip Bgm;
    }

    /// <summary>
    /// [OOP: Interface Implementation, Encapsulation &amp; Single Responsibility — Materi Minggu 4, 7, 10 TP304]
    /// Layanan pemutar suara (SFX &amp; BGM) yang mengimplementasikan kontrak <see cref="IAudioService"/>.
    /// Mengelola AudioSource, memuat file dari Resources/Audio, menyediakan fallback sintetis,
    /// mengatur volume 10 tingkat, mute, dan pembatasan jeda (throttle) agar suara tidak menumpuk.
    /// </summary>
    public sealed class GameAudioService : IAudioService
    {
        public const float SfxBaseVolume = 0.55f;
        public const float MusicBaseVolume = 0.22f;
        public const int VolumeSteps = 10;
        public const int DefaultSfxVolume = 7;
        public const int DefaultMusicVolume = 5;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioClipBank _clips;

        private AudioClip _synthShoot;
        private AudioClip _synthAxe;
        private AudioClip _synthKatana;
        private AudioClip _synthSniper;
        private AudioClip _synthFlame;
        private AudioClip _synthUltimate;
        private AudioClip _synthZombieDeath;
        private AudioClip _synthHurt;
        private AudioClip _synthHeal;
        private AudioClip _synthClick;

        private bool _soundOn = true;
        private bool _musicOn = true;
        private bool _suppressSfx;
        private int _sfxVolume = DefaultSfxVolume;
        private int _musicVolume = DefaultMusicVolume;

        private float _lastZombieAttackTime = -1f;
        private float _lastHurtTime = -1f;
        private float _lastHitZombieTime = -1f;

        public bool IsSoundOn => _soundOn;
        public bool IsMusicOn => _musicOn;
        public int SfxVolumeLevel => _sfxVolume;
        public int MusicVolumeLevel => _musicVolume;
        public bool HasReloadClip => _clips.Reload != null;
        public bool IsAnyAudioAudible => (_soundOn && _sfxVolume > 0) || (_musicOn && _musicVolume > 0);

        /// <summary>Menonaktifkan SFX sesaat (dipakai saat sinkronisasi switch awal di Awake).</summary>
        public void SetSuppressSfx(bool suppress) => _suppressSfx = suppress;

        /// <summary>Menginisialisasi AudioSource pada GameObject host dan memuat seluruh klip audio.</summary>
        public void Initialize(GameObject host, AudioClipBank inspectorClips)
        {
            _bgmSource = host.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = MusicBaseVolume;
            _bgmSource.playOnAwake = false;

            _sfxSource = host.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.volume = SfxBaseVolume;
            _sfxSource.playOnAwake = false;

            _synthShoot = ProceduralAudioGenerator.CreateShootClip();
            _synthAxe = ProceduralAudioGenerator.CreateAxeSwingClip();
            _synthKatana = ProceduralAudioGenerator.CreateKatanaSlashClip();
            _synthSniper = ProceduralAudioGenerator.CreateSniperClip();
            _synthFlame = ProceduralAudioGenerator.CreateFlameClip();
            _synthUltimate = ProceduralAudioGenerator.CreateUltimateActivateClip();
            _synthZombieDeath = ProceduralAudioGenerator.CreateZombieDeathClip();
            _synthHurt = ProceduralAudioGenerator.CreateHurtClip();
            _synthHeal = ProceduralAudioGenerator.CreateHealClip();
            _synthClick = ProceduralAudioGenerator.CreateClickClip();

            _clips = new AudioClipBank
            {
                ShootRevolver = ResolveClip(inspectorClips.ShootRevolver, "shoot_revolver"),
                ShootRifle = ResolveClip(inspectorClips.ShootRifle, "shoot_rifle"),
                ShootShotgun = ResolveClip(inspectorClips.ShootShotgun, "shoot_shotgun"),
                ShootSmg = ResolveClip(inspectorClips.ShootSmg, "shoot_smg"),
                ShootLmg = ResolveClip(inspectorClips.ShootLmg, "shoot_lmg"),
                Reload = ResolveClip(inspectorClips.Reload, "reload"),
                AmmoPickup = ResolveClip(inspectorClips.AmmoPickup, "ammo_pickup"),
                DryFire = ResolveClip(inspectorClips.DryFire, "dry_fire"),
                HitZombie = ResolveClip(inspectorClips.HitZombie, "hit_zombie"),
                ZombieDeath = ResolveClip(inspectorClips.ZombieDeath, "zombie_death"),
                ZombieAttack = ResolveClip(inspectorClips.ZombieAttack, "zombie_attack"),
                PlayerHurt = ResolveClip(inspectorClips.PlayerHurt, "player_hurt"),
                Heal = ResolveClip(inspectorClips.Heal, "heal"),
                UiClick = ResolveClip(inspectorClips.UiClick, "ui_click"),
                Purchase = ResolveClip(inspectorClips.Purchase, "purchase"),
                Win = ResolveClip(inspectorClips.Win, "win_jingle"),
                Lose = ResolveClip(inspectorClips.Lose, "lose_jingle"),
                Bgm = ResolveClip(inspectorClips.Bgm, "bgm")
            };

            _bgmSource.clip = _clips.Bgm != null ? _clips.Bgm : ProceduralAudioGenerator.CreateDarkSurvivalBgmClip();
            if (_musicOn) _bgmSource.Play();
        }

        public void SetSoundEnabled(bool on)
        {
            _soundOn = on;
            if (on && _sfxVolume == 0) SetSfxVolumeLevel(DefaultSfxVolume);
        }

        public void SetMusicEnabled(bool on)
        {
            _musicOn = on;
            if (on && _musicVolume == 0) SetMusicVolumeLevel(DefaultMusicVolume);
            if (_bgmSource != null)
            {
                _bgmSource.mute = !on;
                if (on && !_bgmSource.isPlaying) _bgmSource.Play();
            }
        }

        public void SetSfxVolumeLevel(int level)
        {
            _sfxVolume = Mathf.Clamp(level, 0, VolumeSteps);
            if (_sfxSource != null)
                _sfxSource.volume = SfxBaseVolume * _sfxVolume / DefaultSfxVolume;
        }

        public void SetMusicVolumeLevel(int level)
        {
            _musicVolume = Mathf.Clamp(level, 0, VolumeSteps);
            if (_bgmSource != null)
                _bgmSource.volume = MusicBaseVolume * _musicVolume / DefaultMusicVolume;
        }

        public void ResetToDefaults()
        {
            _soundOn = true;
            _musicOn = true;
            SetSfxVolumeLevel(DefaultSfxVolume);
            SetMusicVolumeLevel(DefaultMusicVolume);
            SetMusicEnabled(true);
        }

        public void PlayShootSfx(int gunIndex)
        {
            if (gunIndex == 0) PlayOneShot(_synthAxe, _clips.ShootRevolver, 0.72f);
            else if (gunIndex == 1) PlayOneShot(_clips.ShootRifle, _synthShoot, 0.45f);
            else if (gunIndex == 2) PlayOneShot(_clips.ShootShotgun, _synthShoot, 0.80f);
            else if (gunIndex == 3) PlayOneShot(_synthKatana, _clips.ShootSmg, 0.68f);
            else if (gunIndex == 4) PlayOneShot(_clips.ShootLmg != null ? _clips.ShootLmg : _clips.ShootRifle, _synthShoot, 0.62f);
            else if (gunIndex == 5) PlayOneShot(_synthSniper, _clips.ShootShotgun, 0.78f);
            else if (gunIndex == 6) PlayOneShot(_synthFlame, _clips.ShootShotgun, 0.75f);
            else PlayOneShot(_clips.ShootRevolver, _synthShoot, 0.55f);
        }

        public void PlayReloadSfx() => PlayOneShot(_clips.Reload, null, 0.70f);
        public void PlayAmmoPickupSfx() => PlayOneShot(_clips.AmmoPickup, _clips.Reload, 0.70f);
        public void PlayDryFireSfx() => PlayOneShot(_clips.DryFire, _synthClick, 0.60f);

        public void PlayHitZombieSfx()
        {
            // Jeda 0.06 detik agar 7 pellet shotgun tidak menumpuk volume secara ekstrem
            if (Time.unscaledTime - _lastHitZombieTime < 0.06f) return;
            _lastHitZombieTime = Time.unscaledTime;
            PlayOneShot(_clips.HitZombie, null, 0.42f);
        }

        public void PlayZombieDeathSfx() => PlayOneShot(_clips.ZombieDeath, _synthZombieDeath, 0.60f);

        public void PlayZombieAttackSfx()
        {
            if (Time.unscaledTime - _lastZombieAttackTime < 0.35f) return;
            _lastZombieAttackTime = Time.unscaledTime;
            PlayOneShot(_clips.ZombieAttack, null, 0.45f);
        }

        public void PlayPlayerHurtSfx()
        {
            if (Time.unscaledTime - _lastHurtTime < 0.25f) return;
            _lastHurtTime = Time.unscaledTime;
            PlayOneShot(_clips.PlayerHurt, _synthHurt, 0.75f);
        }

        public void PlayHealSfx() => PlayOneShot(_clips.Heal, _synthHeal, 0.70f);
        public void PlayClickSfx() => PlayOneShot(_clips.UiClick, _synthClick, 0.45f);
        public void PlayPurchaseSfx() => PlayOneShot(_clips.Purchase, _synthHeal, 0.70f);
        public void PlayWinSfx() => PlayOneShot(_clips.Win, _synthHeal, 0.80f);
        public void PlayLoseSfx() => PlayOneShot(_clips.Lose, _synthHurt, 0.80f);
        public void PlayErrorSfx() => PlayOneShot(null, _synthHurt, 0.60f);
        public void PlayUltimateSfx() => PlayOneShot(_synthUltimate, _clips.Win, 0.85f);

        private void PlayOneShot(AudioClip clip, AudioClip fallback, float volume)
        {
            AudioClip chosen = clip != null ? clip : fallback;
            if (_soundOn && !_suppressSfx && _sfxSource != null && chosen != null)
            {
                _sfxSource.PlayOneShot(chosen, volume);
            }
        }

        private static AudioClip ResolveClip(AudioClip assigned, string resourceName)
        {
            return assigned != null ? assigned : Resources.Load<AudioClip>("Audio/" + resourceName);
        }
    }
}
