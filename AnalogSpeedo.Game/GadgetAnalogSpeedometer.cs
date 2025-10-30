using DV.Customization;
using DV.Customization.Gadgets;
using UnityEngine;

namespace AnalogSpeedo.Game
{
    public class GadgetAnalogSpeedometer : GadgetBase
    {
        // Reference to the needle transform that will rotate
        public Transform? needleTransform;

        // Speed range configuration
        public float minSpeed;
        public float maxSpeed = 120f; // km/h

        // Rotation configuration (in degrees)
        public float minAngle = 0f;
        public float maxAngle = -270f;

        // Axis to rotate around (default is Z axis for typical gauge)
        public Vector3 rotationAxis = Vector3.forward;

        // Needle shake settings
        public bool enableNeedleShake = true;
        public float maxShakeIntensity = 8f;
        public float shakeFrequency = 12f;

        // Needle overrotation settings
        public bool enableNeedleOverrotation = false;
        public float overrotationMultiplier = 1.5f;

        private TrainCar? trainCar;

        public void Start()
        {
            // Find the needle transform if not set
            if (needleTransform == null)
            {
                // Look for a child object named "Needle" or use the first child
                var needleObj = transform.Find("Needle");
                if (needleObj != null)
                {
                    needleTransform = needleObj;
                }
                else if (transform.childCount > 0)
                {
                    needleTransform = transform.GetChild(0);
                }

                if (needleTransform == null)
                {
                    Main.Error($"Speedometer needle transform not found on {gameObject.name}!");
                    return;
                }
            }

            trainCar = TrainCar;

            if (trainCar == null)
            {
                Main.Warning("Speedometer is not attached to a train car!");
            }
        }

        public void Update()
        {
            if (needleTransform == null || trainCar == null)
            {
                return;
            }

            
            // Get current speed in km/h
            float speedKMH;
            if (TryReadPort(STDSimPort.WheelSpeedKMH, out var speed))
            {
                speedKMH = Mathf.Abs(speed);
            }
            else
            {
                speedKMH = trainCar.GetAbsSpeed() * 3.6f;
            }

            float targetAngle;

            // Handle needle behavior when exceeding max speed
            if (speedKMH > maxSpeed)
            {
                if (enableNeedleShake)
                {
                    // Shake mode: needle vibrates at max angle
                    float overspeedFactor = (speedKMH - maxSpeed) / maxSpeed;
                    float currentShakeIntensity = maxShakeIntensity * Mathf.Sqrt(Mathf.Min(overspeedFactor, 1f));
                    float shakeAngle = Mathf.Sin(Time.time * shakeFrequency * 2f * Mathf.PI) * currentShakeIntensity;
                    targetAngle = maxAngle + shakeAngle;
                }
                else if (enableNeedleOverrotation)
                {
                    // Overrotation mode: needle continues rotating past maxAngle
                    float effectiveMaxAngle = maxAngle * overrotationMultiplier;
                    float normalizedSpeed = Mathf.InverseLerp(minSpeed, maxSpeed * overrotationMultiplier, speedKMH);
                    targetAngle = Mathf.Lerp(minAngle, effectiveMaxAngle, normalizedSpeed);
                }
                else
                {
                    // Default: clamp at maxAngle
                    targetAngle = maxAngle;
                }
            }
            else
            {
                // Normal operation: interpolate between min and max angles
                float normalizedSpeed = Mathf.InverseLerp(minSpeed, maxSpeed, speedKMH);
                targetAngle = Mathf.Lerp(minAngle, maxAngle, normalizedSpeed);
            }

            // Apply rotation to needle
            needleTransform.localRotation = Quaternion.Euler(rotationAxis * targetAngle);
        }
    }
}
