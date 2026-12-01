#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Matar.EditorTools
{
    public static class RangerImportAudit
    {
        private const string ModelPath = "Assets/Art/Heroes/Ranger/ranger_animated.glb";

        [MenuItem("MATAR/Characters/Ranger/Audit Imported Model")]
        public static void Audit()
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            if (model == null)
            {
                Debug.LogError($"Ranger model not found at {ModelPath}. Copy the original GLB into this exact path first.");
                return;
            }

            var instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
            if (instance == null)
            {
                Debug.LogError("Unity could not instantiate the Ranger model.");
                return;
            }

            try
            {
                var renderers = instance.GetComponentsInChildren<Renderer>(true);
                var animators = instance.GetComponentsInChildren<Animator>(true);
                var clips = AssetDatabase.LoadAllAssetsAtPath(ModelPath)
                    .OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__", System.StringComparison.Ordinal))
                    .ToArray();

                var bounds = new Bounds(instance.transform.position, Vector3.zero);
                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);

                Debug.Log(
                    $"[MATAR Ranger Audit] Renderers={renderers.Length}, " +
                    $"Animators={animators.Length}, Clips={clips.Length}, " +
                    $"WorldHeight={bounds.size.y:F3}m, Materials={renderers.Sum(r => r.sharedMaterials.Length)}");

                foreach (var clip in clips)
                    Debug.Log($"[MATAR Ranger Clip] {clip.name}: {clip.length:F2}s, loop={clip.isLooping}");

                if (renderers.Length == 0) Debug.LogError("Ranger has no renderers.");
                if (animators.Length == 0) Debug.LogError("Ranger has no Animator component.");
                if (clips.Length == 0) Debug.LogError("No animation clips were imported.");
                if (bounds.size.y < 0.5f || bounds.size.y > 4f)
                    Debug.LogWarning("Ranger height is outside the expected 0.5–4m import range; inspect model scale.");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }
    }
}
#endif
