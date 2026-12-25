using NovaSpace.Core;
using UnityEngine;
using UnityEngine.UI;

namespace NovaSpace.XR
{
    /// <summary>
    /// Gyroscope-based 3DoF Lite AR rig with live WebCamTexture passthrough for devices without ARCore.
    /// </summary>
    public sealed class LiteARRig : MonoBehaviour, ISpatialRig
    {
        [Header("Camera & Rig")]
        [SerializeField] private Transform rigRoot;
        [SerializeField] private Camera liteCamera;

        [Header("Passthrough Backdrop")]
        [SerializeField] private RawImage passthroughFeedImage;
        [SerializeField] private Canvas passthroughCanvas;

        private WebCamTexture _webCamTexture;
        private Quaternion _gyroYawOffset = Quaternion.identity;
        private bool _isActive;

        public SpatialRuntimeMode Mode => SpatialRuntimeMode.LiteAR;
        public Transform HeadTransform => liteCamera != null ? liteCamera.transform : transform;
        public Camera ActiveCamera => liteCamera;
        public bool SupportsPassthrough => true;

        public void Activate()
        {
            _isActive = true;
            gameObject.SetActive(true);
            if (liteCamera != null) liteCamera.enabled = true;

            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
            }

            StartPassthroughCamera();
            Recenter();
        }

        public void Deactivate()
        {
            _isActive = false;
            StopPassthroughCamera();
            if (liteCamera != null) liteCamera.enabled = false;
            gameObject.SetActive(false);
        }

        public void Recenter()
        {
            if (liteCamera == null) return;
            var currentForward = Vector3.ProjectOnPlane(liteCamera.transform.forward, Vector3.up);
            if (currentForward.sqrMagnitude > 0.001f)
            {
                float currentYaw = Quaternion.LookRotation(currentForward, Vector3.up).eulerAngles.y;
                _gyroYawOffset = Quaternion.Euler(0f, -currentYaw, 0f);
            }
        }

        private void Update()
        {
            if (!_isActive || liteCamera == null || !SystemInfo.supportsGyroscope) return;

            Quaternion rawAttitude = Input.gyro.attitude;
            Quaternion unityAttitude = new Quaternion(rawAttitude.x, rawAttitude.y, -rawAttitude.z, -rawAttitude.w);
            Quaternion landscapeFix = Quaternion.Euler(90f, 0f, 0f) * unityAttitude;

            if (rigRoot != null)
            {
                rigRoot.rotation = _gyroYawOffset;
            }
            liteCamera.transform.localRotation = landscapeFix;
        }

        private void StartPassthroughCamera()
        {
            if (passthroughFeedImage == null || WebCamTexture.devices == null || WebCamTexture.devices.Length == 0)
            {
                if (passthroughCanvas != null) passthroughCanvas.enabled = false;
                return;
            }

            string selectedDevice = WebCamTexture.devices[0].name;
            for (int i = 0; i < WebCamTexture.devices.Length; i++)
            {
                if (!WebCamTexture.devices[i].isFrontFacing)
                {
                    selectedDevice = WebCamTexture.devices[i].name;
                    break;
                }
            }

            _webCamTexture = new WebCamTexture(selectedDevice, 1280, 720, 30);
            passthroughFeedImage.texture = _webCamTexture;
            if (passthroughCanvas != null) passthroughCanvas.enabled = true;
            _webCamTexture.Play();
        }

        private void StopPassthroughCamera()
        {
            if (_webCamTexture != null)
            {
                if (_webCamTexture.isPlaying)
                {
                    _webCamTexture.Stop();
                }
                Destroy(_webCamTexture);
                _webCamTexture = null;
            }

            if (passthroughCanvas != null) passthroughCanvas.enabled = false;
        }
    }
}
