using NovaSpace.Core;
using NovaSpace.XR;
using UnityEngine;

namespace NovaSpace.Environments
{
    /// <summary>
    /// Coordinates switching between Passthrough, Mountain, Space, and Studio environments
    /// while respecting whether the active spatial rig supports passthrough.
    /// </summary>
    public sealed class EnvironmentManager : MonoBehaviour
    {
        [SerializeField] private ProceduralEnvironmentBuilder builder;
        [SerializeField] private SpatialModeController modeController;

        public EnvironmentKind CurrentEnvironment { get; private set; } = EnvironmentKind.Mountain;

        private void Awake()
        {
            if (builder == null)
            {
                builder = GetComponent<ProceduralEnvironmentBuilder>();
                if (builder == null)
                {
                    builder = gameObject.AddComponent<ProceduralEnvironmentBuilder>();
                }
            }
            builder.EnsureBuilt();
        }

        private void OnEnable()
        {
            EventBus.Subscribe<SpatialModeChangedEvent>(OnSpatialModeChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<SpatialModeChangedEvent>(OnSpatialModeChanged);
        }

        private void Start()
        {
            var settings = AppBootstrap.Instance != null ? AppBootstrap.Instance.Settings : new SettingsStore();
            SetEnvironment(settings.SelectedEnvironment, persist: false);
        }

        public void SetEnvironment(EnvironmentKind environment, bool persist = true)
        {
            bool supportsPassthrough = modeController != null &&
                                       modeController.ActiveRig != null &&
                                       modeController.ActiveRig.SupportsPassthrough;

            if (environment == EnvironmentKind.Passthrough && !supportsPassthrough)
            {
                environment = EnvironmentKind.Mountain;
            }

            CurrentEnvironment = environment;
            builder.ApplyEnvironment(environment);

            if (persist && AppBootstrap.Instance != null)
            {
                AppBootstrap.Instance.Settings.SelectedEnvironment = environment;
            }

            EventBus.Publish(new EnvironmentChangedEvent(environment));
        }

        public void CycleEnvironment()
        {
            int next = ((int)CurrentEnvironment + 1) % 4;
            SetEnvironment((EnvironmentKind)next);
        }

        private void OnSpatialModeChanged(SpatialModeChangedEvent evt)
        {
            SetEnvironment(CurrentEnvironment, persist: false);
        }
    }
}
