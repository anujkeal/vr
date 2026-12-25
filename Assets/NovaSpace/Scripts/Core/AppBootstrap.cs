using UnityEngine;

namespace NovaSpace.Core
{
    /// <summary>
    /// Entry-point bootstrapper configuring mobile 60 FPS targets and shared services.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class AppBootstrap : MonoBehaviour
    {
        [Header("Performance Targets")]
        [SerializeField] private int targetFrameRate = 60;
        [SerializeField] private bool preventScreenSleep = true;

        public static AppBootstrap Instance { get; private set; }
        public SettingsStore Settings { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            Settings = new SettingsStore();
            ConfigureMobileRuntime();
        }

        private void ConfigureMobileRuntime()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;

            if (preventScreenSleep)
            {
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                EventBus.ClearAll();
                Instance = null;
            }
        }
    }
}
