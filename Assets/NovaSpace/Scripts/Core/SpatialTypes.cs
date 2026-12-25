using System;

namespace NovaSpace.Core
{
    /// <summary>
    /// Active spatial rendering & tracking mode selected by auto-detection or user preference.
    /// </summary>
    public enum SpatialRuntimeMode
    {
        ARCore = 0,
        LiteAR = 1,
        CardboardVR = 2,
        FlatTouch3D = 3
    }

    /// <summary>
    /// Virtual or passthrough backdrop environments in NovaSpace.
    /// </summary>
    public enum EnvironmentKind
    {
        Passthrough = 0,
        Mountain = 1,
        Space = 2,
        Studio = 3
    }

    /// <summary>
    /// Built-in NovaSpace spatial applications.
    /// </summary>
    public enum AppId
    {
        Cinema = 0,
        Gallery3D = 1,
        Browser = 2,
        Environments = 3,
        ControlCentre = 4,
        Settings = 5
    }

    /// <summary>
    /// Hardware capability snapshot captured at startup.
    /// </summary>
    [Serializable]
    public struct DeviceCapabilities
    {
        public bool IsAndroid;
        public bool HasCamera;
        public bool HasCameraPermission;
        public bool HasGyroscope;
        public bool SupportsARCore;
        public bool SupportsCardboard;
        public SpatialRuntimeMode RecommendedMode;
    }

    public readonly struct SpatialModeChangedEvent
    {
        public readonly SpatialRuntimeMode PreviousMode;
        public readonly SpatialRuntimeMode CurrentMode;

        public SpatialModeChangedEvent(SpatialRuntimeMode previousMode, SpatialRuntimeMode currentMode)
        {
            PreviousMode = previousMode;
            CurrentMode = currentMode;
        }
    }

    public readonly struct EnvironmentChangedEvent
    {
        public readonly EnvironmentKind Environment;

        public EnvironmentChangedEvent(EnvironmentKind environment)
        {
            Environment = environment;
        }
    }

    public readonly struct AppLaunchRequestedEvent
    {
        public readonly AppId AppId;

        public AppLaunchRequestedEvent(AppId appId)
        {
            AppId = appId;
        }
    }

    public readonly struct RecenterRequestedEvent { }

    public readonly struct SafetyAcknowledgedEvent { }

    public readonly struct OnboardingCompletedEvent { }
}
