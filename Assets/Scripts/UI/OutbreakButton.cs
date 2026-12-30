using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Unity Event Interfaces — Materi Minggu 7 &amp; 10 TP304]
    /// Komponen tombol modular OUTBREAK yang mengimplementasikan interface event pointer Unity
    /// untuk menangani label dinamis, efek hover, dan animasi tekan tombol 3D.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class OutbreakButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Components")]
        [SerializeField] private Button button;
        [SerializeField] private Image buttonImage;
        [SerializeField] private TextMeshProUGUI buttonLabel;
        [SerializeField] private TextMeshProUGUI[] allLabels;

        [Header("Animation Settings")]
        [SerializeField] private float hoverScale = 1.0f;
        [SerializeField] private float clickOffset = 5f;
        [SerializeField, HideInInspector] private float labelOffsetX;

        private Vector3 _originalScale;
        private RectTransform[] _childRects;
        private Vector2[] _childOriginalPositions;

        private void Reset()
        {
            CacheComponents();
        }

        private void Awake()
        {
            CacheComponents();
            _originalScale = transform.localScale;
            CacheChildPositions();
        }

        private void CacheChildPositions()
        {
            int count = transform.childCount;
            _childRects = new RectTransform[count];
            _childOriginalPositions = new Vector2[count];
            for (int i = 0; i < count; i++)
            {
                RectTransform rt = transform.GetChild(i) as RectTransform;
                _childRects[i] = rt;
                if (rt != null)
                {
                    _childOriginalPositions[i] = rt.anchoredPosition;
                }
            }
        }

        private void CacheComponents()
        {
            if (button == null) button = GetComponent<Button>();
            if (buttonImage == null) buttonImage = GetComponent<Image>();
            allLabels = GetComponentsInChildren<TextMeshProUGUI>(true);
            if (buttonLabel == null && allLabels != null && allLabels.Length > 0)
            {
                buttonLabel = allLabels[allLabels.Length - 1];
            }
        }

        public void SetText(string text)
        {
            if (allLabels == null || allLabels.Length == 0) CacheComponents();
            if (allLabels == null) return;
            foreach (var lbl in allLabels)
            {
                if (lbl != null) lbl.text = text;
            }
        }

        public string GetText()
        {
            return buttonLabel != null ? buttonLabel.text : string.Empty;
        }

        // Shifts the labels sideways, e.g. to make room for an icon next to the text
        public void SetLabelOffsetX(float offsetX)
        {
            if (allLabels == null || allLabels.Length == 0) CacheComponents();
            float delta = offsetX - labelOffsetX;
            if (allLabels == null || Mathf.Approximately(delta, 0f)) return;

            labelOffsetX = offsetX;
            foreach (var lbl in allLabels)
            {
                if (lbl != null) lbl.rectTransform.anchoredPosition += new Vector2(delta, 0f);
            }
            CacheChildPositions();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (button != null && button.interactable)
            {
                transform.localScale = _originalScale * hoverScale;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            transform.localScale = _originalScale;
            RestoreLabelPositions();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button != null && button.interactable)
            {
                if (_childRects == null || _childRects.Length != transform.childCount)
                {
                    CacheChildPositions();
                }
                for (int i = 0; i < _childRects.Length; i++)
                {
                    if (_childRects[i] != null)
                    {
                        _childRects[i].anchoredPosition = _childOriginalPositions[i] + new Vector2(0f, -clickOffset);
                    }
                }
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            RestoreLabelPositions();
        }

        private void RestoreLabelPositions()
        {
            if (_childRects == null || _childOriginalPositions == null) return;
            for (int i = 0; i < _childRects.Length && i < _childOriginalPositions.Length; i++)
            {
                if (_childRects[i] != null)
                {
                    _childRects[i].anchoredPosition = _childOriginalPositions[i];
                }
            }
        }
    }
}
