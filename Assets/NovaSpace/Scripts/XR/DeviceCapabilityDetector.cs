using System;
using System.Collections;
using NovaSpace.Core;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

namespace NovaSpace.XR
{
    /// <summary>
    /// Probes device hardware and ARCore availability to choose the best spatial mode:
    /// ARCore (6DoF) -> LiteAR (Gyro + Camera) -> FlatTouch3D (Touch fallback).
    /// </summary>
    public sealed class DeviceCapabilityDetector : MonoBehaviour
    {
        public DeviceCapabilities LastCapabilities { get; private set; }
        public bool IsDetectionComplete { get; private set; }

        public IEnumerator DetectAsync(bool requestCameraPermission, Action<DeviceCapabilities> onComplete)
        {
            IsDetectionComplete = false;

            var caps = new DeviceCapabilities
            {
                IsAndroid = Application.platform == RuntimePlatform.Android,
                HasCamera = WebCamTexture.devices != null && WebCamTexture.devices.Length > 0,
                HasGyroscope = SystemInfo.supportsGyroscope,
                SupportsCardboard = Application.platform == RuntimePlatform.Android && SystemInfo.supportsGyroscope
            };

#if UNITY_ANDROID && !UNITY_EDITOR
            if (requestCameraPermission && !Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                Permission.RequestUserPermission(Permission.Camera);
                float elapsed = 0f;
                while (!Permission.HasUserAuthorizedPermission(Permission.Camera) && elapsed < 10f)
                {
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            caps.HasCameraPermission = Permission.HasUserAuthorizedPermission(Permission.Camera);
#else
            caps.HasCameraPermission = caps.HasCamera;
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
            if (caps.HasCameraPermission)
            {
                if (ARSession.state == ARSessionState.None || ARSession.state == ARSessionState.CheckingAvailability)
                {
                    yield return ARSession.CheckAvailability();
                }

                caps.SupportsARCore = ARSession.state == ARSessionState.Ready ||
                                      ARSession.state == ARSessionState.SessionInitializing ||
                                      ARSession.state == ARSessionState.SessionTracking ||
                                      ARSession.state == ARSessionState.NeedsInstall;
            }
#else
            caps.SupportsARCore = false;
            yield return null;
#endif

            if (caps.SupportsARCore && caps.HasCameraPermission)
            {
                caps.RecommendedMode = SpatialRuntimeMode.ARCore;
            }
            else if (caps.HasGyroscope && caps.HasCamera && caps.HasCameraPermission)
            {
                caps.RecommendedMode = SpatialRuntimeMode.LiteAR;
            }
            else
            {
                caps.RecommendedMode = SpatialRuntimeMode.FlatTouch3D;
            }

            LastCapabilities = caps;
            IsDetectionComplete = true;
            onComplete?.Invoke(caps);
        }
    }
}
