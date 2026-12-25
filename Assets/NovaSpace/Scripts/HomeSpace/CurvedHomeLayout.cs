using System.Collections.Generic;
using NovaSpace.Core;
using UnityEngine;

namespace NovaSpace.UI
{
    /// <summary>
    /// Places floating app icons along a comfortable cylindrical arc in front of the user.
    /// </summary>
    public sealed class CurvedHomeLayout : MonoBehaviour
    {
        [Header("Arc Geometry")]
        [SerializeField] private float arcRadius = 2.15f;
        [SerializeField] private float arcSpanDegrees = 78f;
        [SerializeField] private float verticalOffset = -0.05f;
        [SerializeField] private int maxColumns = 3;
        [SerializeField] private float rowSpacing = 0.42f;

        [Header("Visibility")]
        [SerializeField] private GameObject launcherRoot;

        private readonly List<FloatingAppIcon> _icons = new List<FloatingAppIcon>();

        private void Awake()
        {
            if (launcherRoot == null) launcherRoot = gameObject;
        }

        private void OnEnable()
        {
            EventBus.Subscribe<OnboardingCompletedEvent>(OnOnboardingCompleted);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<OnboardingCompletedEvent>(OnOnboardingCompleted);
        }

        public void SetVisible(bool visible)
        {
            if (launcherRoot != null) launcherRoot.SetActive(visible);
        }

        public void RegisterAndArrange(IEnumerable<FloatingAppIcon> icons)
        {
            _icons.Clear();
            _icons.AddRange(icons);
            Arrange();
        }

        [ContextMenu("Arrange Curved Icons")]
        public void Arrange()
        {
            if (_icons.Count == 0)
            {
                GetComponentsInChildren(true, _icons);
            }

            int total = _icons.Count;
            if (total == 0) return;

            int cols = Mathf.Max(1, maxColumns);
            int rows = Mathf.CeilToInt(total / (float)cols);

            for (int i = 0; i < total; i++)
            {
                int row = i / cols;
                int col = i % cols;
                int itemsInRow = (row == rows - 1 && total % cols != 0) ? total % cols : cols;

                float normalizedX = itemsInRow > 1 ? (col / (float)(itemsInRow - 1)) - 0.5f : 0f;
                float angleDeg = normalizedX * arcSpanDegrees;
                float angleRad = angleDeg * Mathf.Deg2Rad;

                float yOffset = ((rows - 1) * 0.5f - row) * rowSpacing + verticalOffset;
                Vector3 localPos = new Vector3(
                    Mathf.Sin(angleRad) * arcRadius,
                    yOffset,
                    Mathf.Cos(angleRad) * arcRadius);

                Transform iconTransform = _icons[i].transform;
                iconTransform.localPosition = localPos;
                iconTransform.localRotation = Quaternion.Euler(0f, angleDeg, 0f);
                _icons[i].SetRestPosition(localPos);
            }
        }

        private void OnOnboardingCompleted(OnboardingCompletedEvent evt)
        {
            SetVisible(true);
            Arrange();
        }
    }
}
