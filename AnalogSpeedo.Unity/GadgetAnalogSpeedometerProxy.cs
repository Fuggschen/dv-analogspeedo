using custom_item_components;
using UnityEngine;

namespace AnalogSpeedo.Unity
{
    public class GadgetAnalogSpeedometerProxy : GadgetBase
    {
        [Header("Needle Configuration")]
        [Tooltip("The transform that will rotate to indicate speed")]
        public Transform needleTransform;

        [Header("Speed Range")]
        [Tooltip("Minimum speed shown on the gauge (km/h)")]
        public float minSpeed;

        [Tooltip("Maximum speed shown on the gauge (km/h)")]
        public float maxSpeed = 120f;

        [Header("Rotation Settings")]
        [Tooltip("Angle of the needle at minimum speed (degrees)")]
        public float minAngle = -135f;

        [Tooltip("Angle of the needle at maximum speed (degrees)")]
        public float maxAngle = 135f;

        [Tooltip("Axis to rotate around (typically Vector3.forward for Z-axis)")]
        public Vector3 rotationAxis = Vector3.forward;

        [Header("Needle Shake (Redline Effect)")]
        [Tooltip("Enable needle shake when exceeding max speed")]
        public bool enableNeedleShake = true;

        [Tooltip("Maximum shake intensity in degrees when far over max speed")]
        public float maxShakeIntensity = 8f;

        [Tooltip("Shake frequency in oscillations per second (higher = faster shake)")]
        public float shakeFrequency = 12f;

        [Header("Needle Overrotation")]
        [Tooltip("Enable needle to continue rotating beyond maxAngle when exceeding max speed")]
        public bool enableNeedleOverrotation = false;

        [Tooltip("How much further to rotate past maxAngle (1.5 = 50% further, 2.0 = 100% further)")]
        public float overrotationMultiplier = 1.5f;
    }
}
