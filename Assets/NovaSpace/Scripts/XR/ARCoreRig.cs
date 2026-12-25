using NovaSpace.Core;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

namespace NovaSpace.XR
{
    /// <summary>
    /// Full 6DoF ARCore rig using AR Foundation XROrigin and ARSession.
    /// </summary>
    public sealed class ARCoreRig : MonoBehaviour, ISpatialRig
    {
        [SerializeField] private ARSession arSession;
        [SerializeField] private XROrigin xrOrigin;
        [SerializeField] private Camera arCamera;
        [SerializeField] private ARCameraBackground arCameraBackground;
        [SerializeField] private ARPlaneManager planeManager;

        public SpatialRuntimeMode Mode => SpatialRuntimeMode.ARCore;
        public Transform HeadTransform => arCamera != null ? arCamera.transform : transform;
        public Camera ActiveCamera => arCamera;
        public bool SupportsPassthrough => true;

        public void Activate()
        {
            gameObject.SetActive(true);
            if (arSession != null) arSession.enabled = true;
            if (arCamera != null) arCamera.enabled = true;
            if (arCameraBackground != null) arCameraBackground.enabled = true;
            if (planeManager != null) planeManager.enabled = true;
        }

        public void Deactivate()
        {
            if (planeManager != null) planeManager.enabled = false;
            if (arCameraBackground != null) arCameraBackground.enabled = false;
            if (arCamera != null) arCamera.enabled = false;
            if (arSession != null) arSession.enabled = false;
            gameObject.SetActive(false);
        }

        public void Recenter()
        {
            if (xrOrigin == null || arCamera == null) return;

            // Keep ARCore world tracking intact; HomeSpace RecenterController aligns UI to HeadTransform.
            xrOrigin.MatchOriginUpCameraForward(Vector3.up, Vector3.ProjectOnPlane(arCamera.transform.forward, Vector3.up).normalized);
        }
    }
}
