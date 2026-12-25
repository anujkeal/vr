using NovaSpace.Core;
using UnityEngine;

namespace NovaSpace.XR
{
    /// <summary>
    /// Common contract implemented by ARCore, LiteAR, CardboardVR, and FlatTouch3D rigs.
    /// </summary>
    public interface ISpatialRig
    {
        SpatialRuntimeMode Mode { get; }
        Transform HeadTransform { get; }
        Camera ActiveCamera { get; }
        bool SupportsPassthrough { get; }

        void Activate();
        void Deactivate();
        void Recenter();
    }
}
