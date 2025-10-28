using System.Reflection;
using System.Linq;
using custom_item_components;
using custom_item_mod;
using HarmonyLib;
using UnityModManagerNet;
using UnityEngine;
using AnalogSpeedo.Unity;

namespace AnalogSpeedo.Game
{
    public static class Main
    {
        private static UnityModManager.ModEntry Instance { get; set; } = null!;

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Instance = modEntry;

            var harmony = new Harmony(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            // Register the speedometer gadget proxy replacements
            RegisterGadgets();
            return true;
        }

        private static void RegisterGadgets()
        {
            // Register the speedometer gadget
            try
            {
                CustomGadgetBaseMap.RegisterGadgetImplementation(
                    typeof(GadgetAnalogSpeedometerProxy),
                    typeof(GadgetAnalogSpeedometer),
                    (GadgetBase source, ref DV.Customization.Gadgets.GadgetBase target) =>
                    {
                        var replacement = target as GadgetAnalogSpeedometer;
                        if (replacement != null)
                        {
                            CopySpeedometerProxyFields(source, replacement);
                        }
                    }
                );
                Log("Gadget component registered: GadgetAnalogSpeedometerProxy -> GadgetAnalogSpeedometer");
            }
            catch (System.Exception ex)
            {
                Error($"Failed to register speedometer gadget: {ex}");
            }
        }

        private static void CopySpeedometerProxyFields(GadgetBase proxy, GadgetAnalogSpeedometer replacement)
        {
            try
            {
                var proxyType = proxy.GetType();
                replacement.requirements.trainCarPresence = DV.Customization.TrainCarCustomization
                    .TrainCarCustomizerBase
                    .CustomizerTrainCarRequirements.RequireTrainCar;

                // Copy needleTransform
                var needleField = proxyType.GetField("needleTransform");
                if (needleField != null)
                {
                    replacement.needleTransform = needleField.GetValue(proxy) as UnityEngine.Transform;
                }

                // Copy speed range
                var minSpeedField = proxyType.GetField("minSpeed");
                if (minSpeedField != null)
                {
                    replacement.minSpeed = (float)minSpeedField.GetValue(proxy);
                }

                var maxSpeedField = proxyType.GetField("maxSpeed");
                if (maxSpeedField != null)
                {
                    replacement.maxSpeed = (float)maxSpeedField.GetValue(proxy);
                }

                // Copy rotation settings
                var minAngleField = proxyType.GetField("minAngle");
                if (minAngleField != null)
                {
                    replacement.minAngle = (float)minAngleField.GetValue(proxy);
                }

                var maxAngleField = proxyType.GetField("maxAngle");
                if (maxAngleField != null)
                {
                    replacement.maxAngle = (float)maxAngleField.GetValue(proxy);
                }

                var rotationAxisField = proxyType.GetField("rotationAxis");
                if (rotationAxisField != null)
                {
                    replacement.rotationAxis = (UnityEngine.Vector3)rotationAxisField.GetValue(proxy);
                }

                // Copy needle shake settings
                var enableShakeField = proxyType.GetField("enableNeedleShake");
                if (enableShakeField != null)
                {
                    replacement.enableNeedleShake = (bool)enableShakeField.GetValue(proxy);
                }

                var maxShakeIntensityField = proxyType.GetField("maxShakeIntensity");
                if (maxShakeIntensityField != null)
                {
                    replacement.maxShakeIntensity = (float)maxShakeIntensityField.GetValue(proxy);
                }

                var shakeFrequencyField = proxyType.GetField("shakeFrequency");
                if (shakeFrequencyField != null)
                {
                    replacement.shakeFrequency = (float)shakeFrequencyField.GetValue(proxy);
                }

                // Copy needle overrotation settings
                var enableOverrotationField = proxyType.GetField("enableNeedleOverrotation");
                if (enableOverrotationField != null)
                {
                    replacement.enableNeedleOverrotation = (bool)enableOverrotationField.GetValue(proxy);
                }

                var overrotationMultiplierField = proxyType.GetField("overrotationMultiplier");
                if (overrotationMultiplierField != null)
                {
                    replacement.overrotationMultiplier = (float)overrotationMultiplierField.GetValue(proxy);
                }

                Log("Speedometer proxy fields copied successfully");
            }
            catch (System.Exception ex)
            {
                Error($"Failed to copy speedometer proxy fields: {ex}");
            }
        }

        public static void Log(string message)
        {
            Instance.Logger.Log(message);
        }

        public static void Warning(string message)
        {
            Instance.Logger.Warning(message);
        }

        public static void Error(string message)
        {
            Instance.Logger.Error(message);
        }
    }

    /// <summary>
    /// Harmony patch to replace texture proxy components when MonoBehaviour awakens
    /// </summary>
    [HarmonyPatch(typeof(GadgetAnalogSpeedometerTextureProxy), "Awake")]
    public static class TextureProxyReplacementPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(GadgetAnalogSpeedometerTextureProxy __instance)
        {
            try
            {
                // Create the replacement component
                var replacement = __instance.gameObject.AddComponent<GadgetAnalogSpeedometerTexture>();

                // Copy material references from proxy to replacement
                replacement.needleMaterial = __instance.needleMaterial;
                replacement.gaugeMaterial = __instance.gaugeMaterial;
                replacement.gaugeBaseMaterial = __instance.gaugeBaseMaterial;
                replacement.glassMaterial = __instance.glassMaterial;

                // Copy material names for full replacement
                replacement.needleGaugeMaterialName = __instance.needleGaugeMaterialName;
                replacement.gaugeBaseMaterialName = __instance.gaugeBaseMaterialName;

                // Copy texture name for texture-only replacement
                replacement.glassTextureName = __instance.glassTextureName;

                Main.Log($"Replaced GadgetAnalogSpeedometerTextureProxy with GadgetAnalogSpeedometerTexture on {__instance.gameObject.name}");

                // Destroy the proxy component
                Object.Destroy(__instance);

                // Prevent the original Awake from running
                return false;
            }
            catch (System.Exception ex)
            {
                Main.Error($"Failed to replace texture proxy: {ex}");
                return true; // Let original Awake run if we fail
            }
        }
    }
}
