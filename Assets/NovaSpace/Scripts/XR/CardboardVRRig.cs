using NovaSpace.Core;
using UnityEngine;

namespace NovaSpace.XR
{
    /// <summary>
    /// Stereoscopic Cardboard VR rig. Uses side-by-side stereo cameras + gyro head tracking,
    /// and integrates with Google Cardboard XR Loader when installed on Android.
    /// </summary>
    public sealed class CardboardVRRig : MonoBehaviour, ISpatialRig
    {
        [Header("Stereo Cameras")]
        [SerializeField] private Transform headPivot;
        [SerializeField] private Camera leftEyeCamera;
        [SerializeField] private Camera rightEyeCamera;
        [SerializeField] private float defaultIpdMeters = 0.064f;

        private bool _isActive;
        private Quaternion _yawOffset = Quaternion.identity;

        public SpatialRuntimeMode Mode => SpatialRuntimeMode.CardboardVR;
        public Transform HeadTransform => headPivot != null ? headPivot : transform;
        public Camera ActiveCamera => leftEyeCamera;
        public bool SupportsPassthrough => false;

        public void Activate()
        {
            _isActive = true;
            gameObject.SetActive(true);
            ApplyStereoLayout();

            if (leftEyeCamera != null) leftEyeCamera.enabled = true;
            if (rightEyeCamera != null) rightEyeCamera.enabled = true;

            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = true;
            }

            Recenter();
        }

        public void Deactivate()
        {
            _isActive = false;
            if (leftEyeCamera != null) leftEyeCamera.enabled = false;
            if (rightEyeCamera != null) rightEyeCamera.enabled = false;
            gameObject.SetActive(false);
        }

        public void Recenter()
        {
            if (headPivot == null) return;
            var flatForward = Vector3.ProjectOnPlane(headPivot.forward, Vector3.up);
            if (flatForward.sqrMagnitude > 0.001f)
            {
                float yaw = Quaternion.LookRotation(flatForward, Vector3.up).eulerAngles.y;
                _yawOffset = Quaternion.Euler(0f, -yaw, 0f);
            }
        }

        public void SetIpd(float ipdMeters)
        {
            defaultIpdMeters = Mathf.Clamp(ipdMeters, 0.052f, 0.075f);
            ApplyStereoLayout();
        }

        private void ApplyStereoLayout()
        {
            float halfIpd = defaultIpdMeters * 0.5f;
            if (leftEyeCamera != null)
            {
                leftEyeCamera.rect = new Rect(0f, 0f, 0.5f, 1f);
                leftEyeCamera.transform.localPosition = new Vector3(-halfIpd, 0f, 0f);
            }
            if (rightEyeCamera != null)
            {
                rightEyeCamera.rect = new Rect(0.5f, 0f, 0.5f, 1f);
                rightEyeCamera.transform.localPosition = new Vector3(halfIpd, 0f, 0f);
            }
        }

        private void Update()
        {
            if (!_isActive || headPivot == null || !SystemInfo.supportsGyroscope) return;

            Quaternion raw = Input.gyro.attitude;
            Quaternion unityAttitude = new Quaternion(raw.x, raw.y, -raw.z, -raw.w);
            headPivot.rotation = _yawOffset * Quaternion.Euler(90f, 0f, 0f) * unityAttitude;
        }
    }
}
