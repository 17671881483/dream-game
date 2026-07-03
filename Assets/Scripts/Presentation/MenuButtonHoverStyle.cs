using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CultivationGame.Presentation
{
    public sealed class MenuButtonHoverStyle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private RectTransform animatedRoot;
        [SerializeField] private Graphic buttonGraphic;
        [SerializeField] private Graphic labelGraphic;
        [SerializeField] private Graphic selectorGraphic;
        [SerializeField] private Color hoverButtonColor = new Color(1f, 0.94f, 0.72f, 1f);
        [SerializeField] private Color pressedButtonColor = new Color(0.78f, 0.66f, 0.44f, 1f);
        [SerializeField] private Color hoverLabelColor = new Color(0.42f, 0.16f, 0.05f, 1f);
        [SerializeField] private float hoverScale = 1.035f;
        [SerializeField] private Vector2 hoverOffset = new Vector2(8f, 0f);
        [SerializeField] private float transitionSpeed = 14f;

        private Vector2 normalPosition;
        private Vector3 normalScale;
        private Color normalButtonColor;
        private Color normalLabelColor;
        private Color normalSelectorColor;
        private bool hovering;
        private bool pressing;
        private bool selected;
        private bool capturedDefaults;

        public void Configure(RectTransform root, Graphic button, Graphic label, Graphic selector)
        {
            animatedRoot = root;
            buttonGraphic = button;
            labelGraphic = label;
            selectorGraphic = selector;
            CaptureDefaults();
            ApplyImmediate();
        }

        public void ConfigureStyle(Color hoverButton, Color pressedButton, Color hoverLabel, float scale, Vector2 offset, float speed)
        {
            hoverButtonColor = hoverButton;
            pressedButtonColor = pressedButton;
            hoverLabelColor = hoverLabel;
            hoverScale = scale;
            hoverOffset = offset;
            transitionSpeed = speed;
        }

        private void Awake()
        {
            CaptureDefaults();
            ApplyImmediate();
        }

        private void Update()
        {
            CaptureDefaults();
            if (!capturedDefaults)
            {
                return;
            }

            var active = hovering || selected || pressing;
            var targetPosition = normalPosition + (active ? hoverOffset : Vector2.zero);
            var targetScale = normalScale * (active ? hoverScale : 1f);
            var targetButtonColor = pressing ? pressedButtonColor : active ? hoverButtonColor : normalButtonColor;
            var targetLabelColor = active ? hoverLabelColor : normalLabelColor;
            var targetSelectorColor = normalSelectorColor;
            targetSelectorColor.a = active ? normalSelectorColor.a : 0f;

            var t = Time.unscaledDeltaTime * transitionSpeed;
            animatedRoot.anchoredPosition = Vector2.Lerp(animatedRoot.anchoredPosition, targetPosition, t);
            animatedRoot.localScale = Vector3.Lerp(animatedRoot.localScale, targetScale, t);
            buttonGraphic.color = Color.Lerp(buttonGraphic.color, targetButtonColor, t);

            if (labelGraphic != null)
            {
                labelGraphic.color = Color.Lerp(labelGraphic.color, targetLabelColor, t);
            }

            if (selectorGraphic != null)
            {
                selectorGraphic.color = Color.Lerp(selectorGraphic.color, targetSelectorColor, t);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovering = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovering = false;
            pressing = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            pressing = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            pressing = false;
        }

        public void OnSelect(BaseEventData eventData)
        {
            selected = true;
        }

        public void OnDeselect(BaseEventData eventData)
        {
            selected = false;
            pressing = false;
        }

        private void CaptureDefaults()
        {
            if (capturedDefaults || animatedRoot == null || buttonGraphic == null)
            {
                return;
            }

            normalPosition = animatedRoot.anchoredPosition;
            normalScale = animatedRoot.localScale;
            normalButtonColor = buttonGraphic.color;
            normalLabelColor = labelGraphic != null ? labelGraphic.color : Color.white;
            normalSelectorColor = selectorGraphic != null ? selectorGraphic.color : Color.clear;
            if (selectorGraphic != null && normalSelectorColor.a <= 0.01f)
            {
                normalSelectorColor.a = 1f;
            }

            capturedDefaults = true;
        }

        private void ApplyImmediate()
        {
            if (!capturedDefaults)
            {
                return;
            }

            animatedRoot.anchoredPosition = normalPosition;
            animatedRoot.localScale = normalScale;
            buttonGraphic.color = normalButtonColor;

            if (labelGraphic != null)
            {
                labelGraphic.color = normalLabelColor;
            }

            if (selectorGraphic != null)
            {
                var hiddenSelectorColor = normalSelectorColor;
                hiddenSelectorColor.a = 0f;
                selectorGraphic.color = hiddenSelectorColor;
            }
        }
    }
}
