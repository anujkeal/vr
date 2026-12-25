using System.Collections;
using System.Collections.Generic;
using NovaSpace.Core;
using UnityEngine;

namespace NovaSpace.XR
{
    /// <summary>
    /// Coordinates auto-detection, rig activation, and runtime switching across all 4 spatial modes.
    /// </summary>
    public sealed class SpatialModeController : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] private DeviceCapabilityDetector capabilityDetector;
        [SerializeField] private ARCoreRig arCoreRig;
        [SerializeField] private LiteARRig liteARRig;
        [SerializeField] private CardboardVRRig cardboardVRRig;
        [SerializeField] private FlatTouch3DRig flatTouch3DRig;

        [Header("Startup Options")]
        [SerializeField] private bool requestCameraPermissionOnBoot = true;

        private readonly Dictionary<SpatialRuntimeMode, ISpatialRig> _rigs = new Dictionary<SpatialRuntimeMode, ISpatialRig>();

        public SpatialRuntimeMode CurrentMode { get; private set; } = SpatialRuntimeMode.FlatTouch3D;
        public ISpatialRig ActiveRig { get; private set; }
        public DeviceCapabilities Capabilities => capabilityDetector != null ? capabilityDetector.LastCapabilities : default;

        private void Awake()
        {
            RegisterRig(arCoreRig);
            RegisterRig(liteARRig);
            RegisterRig(cardboardVRRig);
            RegisterRig(flatTouch3DRig);

            DeactivateAllRigs();
        }

        private IEnumerator Start()
        {
            if (capabilityDetector == null)
            {
                capabilityDetector = GetComponent<DeviceCapabilityDetector>();
                if (capabilityDetector == null)
                {
                    capabilityDetector = gameObject.AddComponent<DeviceCapabilityDetector>();
                }
            }

            DeviceCapabilities detected = default;
            yield return capabilityDetector.DetectAsync(requestCameraPermissionOnBoot, caps => detected = caps);

            var settings = AppBootstrap.Instance != null ? AppBootstrap.Instance.Settings : new SettingsStore();
            var targetMode = settings.HasPreferredMode ? settings.PreferredMode : detected.RecommendedMode;

            // Validate preferred mode against actual hardware so we never boot into a broken rig.
            if (targetMode == SpatialRuntimeMode.ARCore && !detected.SupportsARCore)
            {
                targetMode = detected.RecommendedMode;
            }
            else if (targetMode == SpatialRuntimeMode.LiteAR && (!detected.HasGyroscope || !detected.HasCameraPermission))
            {
                targetMode = detected.RecommendedMode;
            }

            SwitchMode(targetMode, persistPreference: false);
        }

        public void SwitchMode(SpatialRuntimeMode targetMode, bool persistPreference = true)
        {
            if (!_rigs.TryGetValue(targetMode, out var nextRig) || nextRig == null)
            {
                Debug.LogWarning($"[NovaSpace] Rig for mode {targetMode} is missing. Falling back to FlatTouch3D.");
                targetMode = SpatialRuntimeMode.FlatTouch3D;
                nextRig = flatTouch3DRig;
            }

            if (ActiveRig == nextRig && ActiveRig != null)
            {
                return;
            }

            var previousMode = CurrentMode;
            if (ActiveRig != null)
            {
                ActiveRig.Deactivate();
            }

            CurrentMode = targetMode;
            ActiveRig = nextRig;
            ActiveRig?.Activate();

            if (persistPreference && AppBootstrap.Instance != null)
            {
                AppBootstrap.Instance.Settings.PreferredMode = targetMode;
            }

            EventBus.Publish(new SpatialModeChangedEvent(previousMode, CurrentMode));
        }

        public void RecenterActiveRig()
        {
            ActiveRig?.Recenter();
        }

        private void RegisterRig(ISpatialRig rig)
        {
            if (rig != null)
            {
                _rigs[rig.Mode] = rig;
            }
        }

        private void DeactivateAllRigs()
        {
            foreach (var kvp in _rigs)
            {
                kvp.Value?.Deactivate();
            }
        }
    }
}
