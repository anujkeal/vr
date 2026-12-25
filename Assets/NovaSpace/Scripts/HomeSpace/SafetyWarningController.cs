using NovaSpace.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaSpace.UI
{
    /// <summary>
    /// Displays mandatory spatial awareness & comfort safety warnings before entering NovaSpace Home.
    /// </summary>
    public sealed class SafetyWarningController : MonoBehaviour
    {
        [SerializeField] private GameObject modalRoot;
        [SerializeField] private TMP_Text warningBodyText;
        [SerializeField] private Button acknowledgeButton;

        private void Awake()
        {
            if (acknowledgeButton != null)
            {
                acknowledgeButton.onClick.AddListener(Acknowledge);
            }
        }

        private void Start()
        {
            var settings = AppBootstrap.Instance != null ? AppBootstrap.Instance.Settings : new SettingsStore();
            if (settings.IsSafetyAcknowledged)
            {
                Hide();
                EventBus.Publish(new SafetyAcknowledgedEvent());
            }
            else
            {
                Show();
            }
        }

        public void Show()
        {
            if (warningBodyText != null && string.IsNullOrEmpty(warningBodyText.text))
            {
                warningBodyText.text =
                    "NovaSpace Spatial Safety Notice\n\n" +
                    "• Remain aware of your physical surroundings, furniture, and obstacles.\n" +
                    "• Use NovaSpace seated or in a clear, obstacle-free area.\n" +
                    "• Stop immediately if you experience eye strain, dizziness, or discomfort.\n" +
                    "• Never use AR or VR modes while walking outdoors or operating a vehicle.";
            }

            if (modalRoot != null) modalRoot.SetActive(true);
        }

        public void Hide()
        {
            if (modalRoot != null) modalRoot.SetActive(false);
        }

        public void Acknowledge()
        {
            if (AppBootstrap.Instance != null)
            {
                AppBootstrap.Instance.Settings.IsSafetyAcknowledged = true;
            }

            Hide();
            EventBus.Publish(new SafetyAcknowledgedEvent());
        }
    }
}
