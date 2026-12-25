using NovaSpace.Core;
using NovaSpace.XR;
using UnityEngine;

namespace NovaSpace.UI
{
    /// <summary>
    /// Smoothly recenters the Home Space anchor in front of the active rig's horizontal gaze direction.
    /// </summary>
    public sealed class RecenterController : MonoBehaviour
    {
        [SerializeField] private SpatialModeController modeController;
        [SerializeField] private Transform homeSpaceAnchor;
        [SerializeField] private float followSpeed = 10f;

        private Vector3 _targetPosition;
        private Quaternion _targetRotation = Quaternion.identity;
        private bool _isAligning;

        private void OnEnable()
        {
            EventBus.Subscribe<RecenterRequestedEvent>(OnRecenterRequested);
            EventBus.Subscribe<SpatialModeChangedEvent>(OnModeChanged);
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<RecenterRequestedEvent>(OnRecenterRequested);
            EventBus.Unsubscribe<SpatialModeChangedEvent>(OnModeChanged);
        }

        public void RequestRecenter()
        {
            EventBus.Publish(new RecenterRequestedEvent());
        }

        private void OnRecenterRequested(RecenterRequestedEvent evt)
        {
            RecenterNow(immediate: false);
        }

        private void OnModeChanged(SpatialModeChangedEvent evt)
        {
            RecenterNow(immediate: true);
        }

        public void RecenterNow(bool immediate)
        {
            if (modeController == null || modeController.ActiveRig == null || homeSpaceAnchor == null)
                return;

            modeController.RecenterActiveRig();

            Transform head = modeController.ActiveRig.HeadTransform;
            Vector3 flatForward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (flatForward.sqrMagnitude < 0.001f)
            {
                flatForward = Vector3.forward;
            }
            flatForward.Normalize();

            _targetPosition = head.position;
            _targetRotation = Quaternion.LookRotation(flatForward, Vector3.up);

            if (immediate)
            {
                homeSpaceAnchor.SetPositionAndRotation(_targetPosition, _targetRotation);
                _isAligning = false;
            }
            else
            {
                _isAligning = true;
            }
        }

        private void Update()
        {
            if (!_isAligning || homeSpaceAnchor == null) return;

            float t = 1f - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime);
            homeSpaceAnchor.position = Vector3.Lerp(homeSpaceAnchor.position, _targetPosition, t);
            homeSpaceAnchor.rotation = Quaternion.Slerp(homeSpaceAnchor.rotation, _targetRotation, t);

            if (Quaternion.Angle(homeSpaceAnchor.rotation, _targetRotation) < 0.25f &&
                Vector3.Distance(homeSpaceAnchor.position, _targetPosition) < 0.005f)
            {
                homeSpaceAnchor.SetPositionAndRotation(_targetPosition, _targetRotation);
                _isAligning = false;
            }
        }
    }
}
