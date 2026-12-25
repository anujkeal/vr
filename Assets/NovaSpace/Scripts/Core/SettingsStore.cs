using UnityEngine;

namespace NovaSpace.Core
{
    /// <summary>
    /// Persistent lightweight settings storage backed by PlayerPrefs.
    /// </summary>
    public sealed class SettingsStore
    {
        private const string KeySafetyAck = "novaspace.safety_ack";
        private const string KeyOnboardingDone = "novaspace.onboarding_done";
        private const string KeyPreferredMode = "novaspace.preferred_mode";
        private const string KeyHasPreferredMode = "novaspace.has_preferred_mode";
        private const string KeyEnvironment = "novaspace.environment";
        private const string KeyDwellSelectSeconds = "novaspace.dwell_seconds";
        private const string KeyPassthroughDim = "novaspace.passthrough_dim";

        public bool IsSafetyAcknowledged
        {
            get => PlayerPrefs.GetInt(KeySafetyAck, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(KeySafetyAck, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public bool IsOnboardingCompleted
        {
            get => PlayerPrefs.GetInt(KeyOnboardingDone, 0) == 1;
            set
            {
                PlayerPrefs.SetInt(KeyOnboardingDone, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }

        public bool HasPreferredMode => PlayerPrefs.GetInt(KeyHasPreferredMode, 0) == 1;

        public SpatialRuntimeMode PreferredMode
        {
            get => (SpatialRuntimeMode)PlayerPrefs.GetInt(KeyPreferredMode, (int)SpatialRuntimeMode.FlatTouch3D);
            set
            {
                PlayerPrefs.SetInt(KeyHasPreferredMode, 1);
                PlayerPrefs.SetInt(KeyPreferredMode, (int)value);
                PlayerPrefs.Save();
            }
        }

        public void ClearPreferredMode()
        {
            PlayerPrefs.SetInt(KeyHasPreferredMode, 0);
            PlayerPrefs.Save();
        }

        public EnvironmentKind SelectedEnvironment
        {
            get => (EnvironmentKind)PlayerPrefs.GetInt(KeyEnvironment, (int)EnvironmentKind.Mountain);
            set
            {
                PlayerPrefs.SetInt(KeyEnvironment, (int)value);
                PlayerPrefs.Save();
            }
        }

        public float DwellSelectSeconds
        {
            get => Mathf.Clamp(PlayerPrefs.GetFloat(KeyDwellSelectSeconds, 1.1f), 0.5f, 3.0f);
            set
            {
                PlayerPrefs.SetFloat(KeyDwellSelectSeconds, Mathf.Clamp(value, 0.5f, 3.0f));
                PlayerPrefs.Save();
            }
        }

        public float PassthroughDimAmount
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(KeyPassthroughDim, 0.35f));
            set
            {
                PlayerPrefs.SetFloat(KeyPassthroughDim, Mathf.Clamp01(value));
                PlayerPrefs.Save();
            }
        }

        public void ResetOnboardingAndSafety()
        {
            IsSafetyAcknowledged = false;
            IsOnboardingCompleted = false;
        }
    }
}
