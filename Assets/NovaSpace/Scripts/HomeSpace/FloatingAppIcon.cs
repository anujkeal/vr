using NovaSpace.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NovaSpace.UI
{
    /// <summary>
    /// Original NovaSpace floating spatial app tile with hover elevation, gaze highlight, and launch dispatch.
    /// </summary>
    public sealed class FloatingAppIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("App Metadata")]
        [SerializeField] private AppId appId;
        [SerializeField] private string displayName;
        [SerializeField] private Color accentColor = new Color(0.28f, 0.62f, 1.0f, 1.0f);

        [Header("Visual References")]
        [SerializeField] private Renderer glassTileRenderer;
        [SerializeField] private Renderer badgeRenderer;
        [SerializeField] private TMP_Text labelText;
        [SerializeField] private TMP_Text glyphText;

        [Header("Motion")]
        [SerializeField] private float hoverPopDistance = 0.08f;
        [SerializeField] private float hoverScale = 1.08f;
        [SerializeField] private float animSpeed = 12f;

        private static readonly int HighlightProp = Shader.PropertyToID("_Highlight");

        private Vector3 _restLocalPos;
        private Vector3 _restScale = Vector3.one;
        private bool _isHighlighted;
        private float _highlightWeight;
        private MaterialPropertyBlock _propBlock;

        public AppId AppId => appId;

        private void Awake()
        {
            _restLocalPos = transform.localPosition;
            _restScale = transform.localScale;
            _propBlock = new MaterialPropertyBlock();
            ApplyMetadata();
        }

        public void Configure(AppId id, string title, string glyph, Color accent)
        {
            appId = id;
            displayName = title;
            accentColor = accent;
            if (glyphText != null) glyphText.text = glyph;
            ApplyMetadata();
        }

        public void SetRestPosition(Vector3 localPos)
        {
            _restLocalPos = localPos;
        }

        public void SetHighlighted(bool highlighted)
        {
            _isHighlighted = highlighted;
        }

        public void TriggerSelect()
        {
            EventBus.Publish(new AppLaunchRequestedEvent(appId));
        }

        public void OnPointerEnter(PointerEventData eventData) => SetHighlighted(true);
        public void OnPointerExit(PointerEventData eventData) => SetHighlighted(false);
        public void OnPointerClick(PointerEventData eventData) => TriggerSelect();

        private void Update()
        {
            float target = _isHighlighted ? 1f : 0f;
            _highlightWeight = Mathf.Lerp(_highlightWeight, target, 1f - Mathf.Exp(-animSpeed * Time.unscaledDeltaTime));

            Vector3 popOffset = transform.localRotation * (Vector3.back * (hoverPopDistance * _highlightWeight));
            transform.localPosition = _restLocalPos + popOffset;
            transform.localScale = Vector3.Lerp(_restScale, _restScale * hoverScale, _highlightWeight);

            if (glassTileRenderer != null && _propBlock != null)
            {
                glassTileRenderer.GetPropertyBlock(_propBlock);
                _propBlock.SetFloat(HighlightProp, _highlightWeight);
                glassTileRenderer.SetPropertyBlock(_propBlock);
            }
        }

        private void ApplyMetadata()
        {
            if (labelText != null && !string.IsNullOrEmpty(displayName))
            {
                labelText.text = displayName;
            }

            if (badgeRenderer != null)
            {
                var block = new MaterialPropertyBlock();
                badgeRenderer.GetPropertyBlock(block);
                block.SetColor("_BaseColor", accentColor);
                block.SetColor("_Color", accentColor);
                badgeRenderer.SetPropertyBlock(block);
            }
        }
    }
}
