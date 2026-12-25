using NovaSpace.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NovaSpace.XR
{
    /// <summary>
    /// Flat Touch 3D fallback rig: smooth touch/mouse drag orbit + optional virtual gyro look.
    /// </summary>
    public sealed class FlatTouch3DRig : MonoBehaviour, ISpatialRig
    {
        [SerializeField] private Camera flatCamera;
        [SerializeField] private float lookSensitivity = 0.16f;
        [SerializeField] private float smoothing = 12f;
        [SerializeField] private float minPitch = -60f;
        [SerializeField] private float maxPitch = 65f;

        private float _targetYaw;
        private float _targetPitch;
        private float _currentYaw;
        private float _currentPitch;
        private bool _isActive;
        private bool _isDragging;
        private Vector2 _lastPointerPos;

        public SpatialRuntimeMode Mode => SpatialRuntimeMode.FlatTouch3D;
        public Transform HeadTransform => flatCamera != null ? flatCamera.transform : transform;
        public Camera ActiveCamera => flatCamera;
        public bool SupportsPassthrough => false;

        public void Activate()
        {
            _isActive = true;
            gameObject.SetActive(true);
            if (flatCamera != null) flatCamera.enabled = true;
            Recenter();
        }

        public void Deactivate()
        {
            _isActive = false;
            _isDragging = false;
            if (flatCamera != null) flatCamera.enabled = false;
            gameObject.SetActive(false);
        }

        public void Recenter()
        {
            _targetYaw = 0f;
            _targetPitch = 0f;
        }

        private void Update()
        {
            if (!_isActive || flatCamera == null) return;

            HandlePointerDrag();

            float t = 1f - Mathf.Exp(-smoothing * Time.unscaledDeltaTime);
            _currentYaw = Mathf.Lerp(_currentYaw, _targetYaw, t);
            _currentPitch = Mathf.Lerp(_currentPitch, _targetPitch, t);

            flatCamera.transform.localRotation = Quaternion.Euler(_currentPitch, _currentYaw, 0f);
        }

        private void HandlePointerDrag()
        {
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                        return;
                    _isDragging = true;
                    _lastPointerPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Moved && _isDragging)
                {
                    ApplyDelta(touch.position - _lastPointerPos);
                    _lastPointerPos = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    _isDragging = false;
                }
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    return;
                _isDragging = true;
                _lastPointerPos = Input.mousePosition;
            }
            else if (Input.GetMouseButton(0) && _isDragging)
            {
                Vector2 current = Input.mousePosition;
                ApplyDelta(current - _lastPointerPos);
                _lastPointerPos = current;
            }
            else if (Input.GetMouseButtonUp(0))
            {
                _isDragging = false;
            }
        }

        private void ApplyDelta(Vector2 delta)
        {
            _targetYaw += delta.x * lookSensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch - delta.y * lookSensitivity, minPitch, maxPitch);
        }
    }
}
