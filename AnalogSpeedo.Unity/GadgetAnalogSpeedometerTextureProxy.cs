using UnityEngine;

namespace AnalogSpeedo.Unity
{
    public class GadgetAnalogSpeedometerTextureProxy : MonoBehaviour
    {
        [Header("Material References")]
        [Tooltip("The material for the speedometer needle (will be replaced with game material)")]
        public Material needleMaterial;

        [Tooltip("The material for the gauge body/face (will be replaced with game material)")]
        public Material gaugeMaterial;

        [Tooltip("The material for the gauge base (will be replaced with game material)")]
        public Material gaugeBaseMaterial;

        [Tooltip("The material for the glass cover (only texture will be replaced)")]
        public Material glassMaterial;

        [Header("Material Names (Full Replacement)")]
        [Tooltip("Material name for the needle and gauge (e.g., LocoS282A_Gauges)")]
        public string needleGaugeMaterialName = "LocoS282A_Gauges";

        [Tooltip("Material name for the gauge base (e.g., LocoS282A_Interior)")]
        public string gaugeBaseMaterialName = "LocoS282A_Interior";

        [Header("Texture Names (Texture-Only Replacement)")]
        [Tooltip("Texture name for the glass (e.g., window_d)")]
        public string glassTextureName = "window_d";

        // This method exists so the game-side Harmony patch can intercept it
        private void Awake()
        {
            // This will be replaced by the Harmony patch before it executes
        }
    }
}
