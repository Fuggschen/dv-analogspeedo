using System.Linq;
using UnityEngine;

namespace AnalogSpeedo.Game
{
    public class GadgetAnalogSpeedometerTexture : MonoBehaviour
    {
        // Material references - these will be replaced or modified
        public Material? needleMaterial;
        public Material? gaugeMaterial;
        public Material? gaugeBaseMaterial;
        public Material? glassMaterial;

        // Material names for full replacement
        public string needleGaugeMaterialName = "LocoS282A_Gauges";
        public string gaugeBaseMaterialName = "LocoS282A_Interior";

        // Texture name for texture-only replacement
        public string glassTextureName = "window_d";

        public void Start()
        {
            try
            {
                ApplyMaterials();
            }
            catch (System.Exception ex)
            {
                Main.Error($"Failed to apply materials/textures on {gameObject.name}: {ex}");
            }
        }

        private void ApplyMaterials()
        {
            // Replace needle material with game material
            if (needleMaterial != null && !string.IsNullOrEmpty(needleGaugeMaterialName))
            {
                var gameMaterial = FindMaterial(needleGaugeMaterialName);
                if (gameMaterial != null)
                {
                    var renderer = FindRendererWithMaterial(needleMaterial);
                    if (renderer != null)
                    {
                        ReplaceMaterialOnRenderer(renderer, needleMaterial, gameMaterial, "Needle");
                    }
                    else
                    {
                        Main.Warning($"Could not find renderer for needle material on {gameObject.name}");
                    }
                }
            }

            // Replace gauge material with game material
            if (gaugeMaterial != null && !string.IsNullOrEmpty(needleGaugeMaterialName))
            {
                var gameMaterial = FindMaterial(needleGaugeMaterialName);
                if (gameMaterial != null)
                {
                    var renderer = FindRendererWithMaterial(gaugeMaterial);
                    if (renderer != null)
                    {
                        ReplaceMaterialOnRenderer(renderer, gaugeMaterial, gameMaterial, "Gauge");
                    }
                    else
                    {
                        Main.Warning($"Could not find renderer for gauge material on {gameObject.name}");
                    }
                }
            }

            // Replace gauge base material with game material
            if (gaugeBaseMaterial != null && !string.IsNullOrEmpty(gaugeBaseMaterialName))
            {
                var gameMaterial = FindMaterial(gaugeBaseMaterialName);
                if (gameMaterial != null)
                {
                    var renderer = FindRendererWithMaterial(gaugeBaseMaterial);
                    if (renderer != null)
                    {
                        ReplaceMaterialOnRenderer(renderer, gaugeBaseMaterial, gameMaterial, "Gauge Base");
                    }
                    else
                    {
                        Main.Warning($"Could not find renderer for gauge base material on {gameObject.name}");
                    }
                }
            }

            // Apply texture only to glass material (keep other properties)
            if (glassMaterial != null && !string.IsNullOrEmpty(glassTextureName))
            {
                ApplyTextureToMaterial(glassMaterial, glassTextureName, "Glass");
            }

            Main.Log($"Successfully applied materials and textures to {gameObject.name}");
        }

        private Material? FindMaterial(string materialName)
        {
            var allMaterials = Resources.FindObjectsOfTypeAll<Material>();
            var material = allMaterials.FirstOrDefault(m => m.name == materialName);

            if (material == null)
            {
                Main.Error($"Material '{materialName}' not found on {gameObject.name}! " +
                          $"Available materials (first 20): {string.Join(", ", allMaterials.Select(m => m.name).Take(20))}");
                return null;
            }

            Main.Log($"Found material '{materialName}'");
            return material;
        }

        private Renderer? FindRendererWithMaterial(Material targetMaterial)
        {
            // Search in this GameObject and all children
            var renderers = GetComponentsInChildren<Renderer>(true);
            foreach (var renderer in renderers)
            {
                if (renderer.sharedMaterials.Contains(targetMaterial))
                {
                    return renderer;
                }
            }
            return null;
        }

        private void ReplaceMaterialOnRenderer(Renderer renderer, Material oldMaterial, Material newMaterial, string materialType)
        {
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (materials[i] == oldMaterial)
                {
                    materials[i] = newMaterial;
                    Main.Log($"Replaced {materialType} material with '{newMaterial.name}' on {renderer.gameObject.name}");
                }
            }
            renderer.sharedMaterials = materials;
        }

        private void ApplyTextureToMaterial(Material material, string textureName, string materialType)
        {
            var allTextures = Resources.FindObjectsOfTypeAll<Texture2D>();
            var texture = allTextures.FirstOrDefault(t => t.name == textureName);

            if (texture == null)
            {
                Main.Error($"Texture '{textureName}' not found for {materialType} material on {gameObject.name}! " +
                          $"Available textures (first 20): {string.Join(", ", allTextures.Select(t => t.name).Take(20))}");
                return;
            }

            material.mainTexture = texture;
            Main.Log($"Applied texture '{textureName}' to {materialType} material");
        }
    }
}
