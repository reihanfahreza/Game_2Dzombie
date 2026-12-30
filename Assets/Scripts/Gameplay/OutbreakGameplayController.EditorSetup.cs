using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Separation of Concerns — Bagian Editor Setup untuk <see cref="OutbreakGameplayController"/>]
    /// Menyimpan seluruh helper wiring referensi Scene &amp; Sprite yang hanya dipanggil oleh
    /// Editor Scene Builder/Updater agar kelas gameplay utama tetap bersih dan mudah dibaca.
    /// </summary>
    public partial class OutbreakGameplayController
    {
        public void Setup(
            CharacterSpriteSet hero, CharacterSpriteSet walker, CharacterSpriteSet heavy,
            RectTransform world, Image bgImg, Sprite defBg, Sprite m2Bg,
            RectTransform heroRt, Image heroImg, RectTransform shadowRt,
            Image hpFill, TextMeshProUGUI[] hpTxts, TextMeshProUGUI[] nameTxts,
            TextMeshProUGUI[] ammoTxts, TextMeshProUGUI ammoLbl,
            TextMeshProUGUI[] medkitTxts, TextMeshProUGUI[] ammoBoxTxts,
            Image objFill, Image hudWeapon)
        {
            heroSprites = hero;
            walkerSprites = walker;
            heavySprites = heavy;
            gameplayWorld = world;
            stageBgImage = bgImg;
            defaultBgSprite = defBg;
            mission2BgSprite = m2Bg;
            heroRect = heroRt;
            heroImage = heroImg;
            heroShadowRect = shadowRt;
            hpFillImage = hpFill;
            hpValueTexts = hpTxts;
            weaponNameTexts = nameTxts;
            ammoCountTexts = ammoTxts;
            ammoLabelText = ammoLbl;
            medkitCountTexts = medkitTxts;
            ammoBoxCountTexts = ammoBoxTxts;
            objProgressFillImage = objFill;
            hudWeaponImage = hudWeapon;
        }

        public void SetupHeroDefault(CharacterSpriteSet hero) => heroSprites = hero;
        public void SetupHeroRoster(CharacterSpriteSet[] roster) => heroRoster = roster;
        public void SetupHeroGunRoster(CharacterSpriteSet[] gunRoster) => heroGunRoster = gunRoster;

        public void SetupZombieRoster(
            CharacterSpriteSet walker, CharacterSpriteSet runner, CharacterSpriteSet heavy,
            CharacterSpriteSet riot, CharacterSpriteSet toxic, CharacterSpriteSet boss)
        {
            if (HasFrames(walker)) walkerSprites = walker;
            runnerSprites = runner;
            if (HasFrames(heavy)) heavySprites = heavy;
            riotSprites = riot;
            toxicSprites = toxic;
            bossSprites = boss;
        }

        public void SetupAlerts(
            Image vignette, GameObject chip, GameObject ammoHighlight,
            GameObject bossRoot, Image bossFill, TextMeshProUGUI[] bossPercentTxts, Sprite[] zombieBars)
        {
            zombieBarSprites = zombieBars;
            lowHpVignette = vignette;
            lowHpChip = chip;
            ammoBoxHighlight = ammoHighlight;
            bossBarRoot = bossRoot;
            bossBarFill = bossFill;
            bossBarPercentTexts = bossPercentTxts;
        }
    }
}
