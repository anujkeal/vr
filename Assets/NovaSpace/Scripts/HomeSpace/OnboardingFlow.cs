using NovaSpace.Core;
using NovaSpace.XR;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace NovaSpace.UI
{
    /// <summary>
    /// Lightweight 3-step NovaSpace onboarding flow shown after the first-launch safety notice.
    /// </summary>
    public sealed class OnboardingFlow : MonoBehaviour
    {
        [SerializeField] private GameObject onboardingRoot;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;
        [SerializeField] private TMP_Text stepCounterText;
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextButtonLabel;
        [SerializeField] private SpatialModeController modeController;

        private int _stepIndex;

        private void Awake()
        {
            if (nextButton != null)
            {
                nextButton.onClick.AddListener(AdvanceStep);
            }
            if (onboardingRoot != null)
            {
                onboardingRoot.SetActive(false);
            }
        }

        private void OnEnable()
        {
            EventBus.Subscribe<SafetyAcknowledgedEvent>(OnSafetyAcknowledged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<SafetyAcknowledgedEvent>(OnSafetyAcknowledged);
        }

        private void OnSafetyAcknowledged(SafetyAcknowledgedEvent evt)
        {
            var settings = AppBootstrap.Instance != null ? AppBootstrap.Instance.Settings : new SettingsStore();
            if (settings.IsOnboardingCompleted)
            {
                if (onboardingRoot != null) onboardingRoot.SetActive(false);
                EventBus.Publish(new OnboardingCompletedEvent());
                return;
            }

            _stepIndex = 0;
            if (onboardingRoot != null) onboardingRoot.SetActive(true);
            RenderStep();
        }

        public void AdvanceStep()
        {
            _stepIndex++;
            if (_stepIndex >= 3)
            {
                CompleteOnboarding();
                return;
            }
            RenderStep();
        }

        private void RenderStep()
        {
            string activeMode = modeController != null ? modeController.CurrentMode.ToString() : "Auto";

            switch (_stepIndex)
            {
                case 0:
                    SetCopy("Welcome to NovaSpace",
                        "Your spatial computing workspace for Android. Floating apps, environments, and media sit naturally around you.",
                        "1 / 3", "Continue");
                    break;
                case 1:
                    SetCopy("Adaptive Spatial Mode",
                        $"Detected mode: {activeMode}.\nNovaSpace automatically adapts between ARCore, Lite AR, Cardboard VR, and Touch 3D.",
                        "2 / 3", "Continue");
                    break;
                case 2:
                    SetCopy("Look, Select & Recenter",
                        "Gaze or point to highlight floating icons, tap or pinch to open, and use the Recenter button anytime to bring Home Space in front of you.",
                        "3 / 3", "Enter NovaSpace");
                    break;
            }
        }

        private void SetCopy(string title, string body, string step, string buttonLabel)
        {
            if (titleText != null) titleText.text = title;
            if (bodyText != null) bodyText.text = body;
            if (stepCounterText != null) stepCounterText.text = step;
            if (nextButtonLabel != null) nextButtonLabel.text = buttonLabel;
        }

        private void CompleteOnboarding()
        {
            if (AppBootstrap.Instance != null)
            {
                AppBootstrap.Instance.Settings.IsOnboardingCompleted = true;
            }
            if (onboardingRoot != null) onboardingRoot.SetActive(false);
            EventBus.Publish(new OnboardingCompletedEvent());
        }
    }
}
