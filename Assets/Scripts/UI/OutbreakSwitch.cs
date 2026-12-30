using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Encapsulation — Materi Minggu 4 &amp; 10 TP304]
    /// Komponen sakelar ON/OFF (toggle switch) untuk pengaturan Sound, Music, Fullscreen, dan HD Graphics
    /// dengan event <see cref="OnValueChanged"/> (Loose Coupling).
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class OutbreakSwitch : MonoBehaviour
    {
        [SerializeField] private Image targetImage;
        [SerializeField] private Sprite onSprite;
        [SerializeField] private Sprite offSprite;
        [SerializeField] private GameObject onLabel;
        [SerializeField] private GameObject offLabel;
        [SerializeField] private bool isOn = true;

        public bool IsOn => isOn;
        public event System.Action<bool> OnValueChanged;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Toggle);
            Apply();
        }

        public void Setup(Image image, Sprite on, Sprite off, GameObject onText, GameObject offText, bool startOn)
        {
            targetImage = image;
            onSprite = on;
            offSprite = off;
            onLabel = onText;
            offLabel = offText;
            isOn = startOn;
            Apply();
        }

        public void Toggle() => SetValue(!isOn);

        public void SetValue(bool value)
        {
            isOn = value;
            Apply();
            OnValueChanged?.Invoke(isOn);
        }

        private void Apply()
        {
            if (targetImage != null) targetImage.sprite = isOn ? onSprite : offSprite;
            if (onLabel != null) onLabel.SetActive(isOn);
            if (offLabel != null) offLabel.SetActive(!isOn);
        }
    }
}
