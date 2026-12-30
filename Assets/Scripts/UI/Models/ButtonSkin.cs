using System;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Data Model &amp; Encapsulation]
    /// Menyimpan 4 sprite state tombol (Normal, Hover, Pressed, Disabled) dan menerapkannya ke komponen Button Unity.
    /// </summary>
    [Serializable]
    public class ButtonSkin
    {
        public Sprite normal;
        public Sprite hover;
        public Sprite pressed;
        public Sprite disabled;

        /// <summary>Menerapkan seluruh state sprite tombol sekaligus ke komponen Button target.</summary>
        public void ApplyTo(Button button)
        {
            if (button == null) return;
            if (normal != null && button.image != null) button.image.sprite = normal;
            button.spriteState = new SpriteState
            {
                highlightedSprite = hover,
                selectedSprite = hover,
                pressedSprite = pressed,
                disabledSprite = disabled
            };
        }
    }
}
