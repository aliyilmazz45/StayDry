using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

var artRoot = "Assets/StayDryArt_v01";
var modelRoot = artRoot + "/Models";
Directory.CreateDirectory(artRoot + "/Prefabs");
Directory.CreateDirectory(artRoot + "/Materials");
Directory.CreateDirectory(artRoot + "/Scenes");
AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
var sourceScene = SceneManager.GetActiveScene();
if (EditorApplication.isPlaying) throw new InvalidOperationException("Art import requires stopped Play Mode.");
if (sourceScene.isDirty) throw new InvalidOperationException("Current scene has unsaved changes; art import has not edited it.");
var gallery = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
SceneManager.SetActiveScene(gallery);
var shader = Shader.Find("Universal Render Pipeline/Lit");
if (shader == null) throw new InvalidOperationException("URP Lit shader missing.");
var materialCache = new Dictionary<string, Material>();
var results = new List<object>();
var modelPaths = Directory.GetFiles(modelRoot, "*.fbx", SearchOption.AllDirectories).Select(p => p.Replace('\\', '/')).OrderBy(p => p).ToArray();
for (int i = 0; i < modelPaths.Length; i++)
{
    var path = modelPaths[i];
    var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
    if (model == null) throw new InvalidOperationException("Model did not import: " + path);
    var name = Path.GetFileNameWithoutExtension(path);
    var root = new GameObject(name);
    var visual = new GameObject("VisualRoot");
    visual.transform.SetParent(root.transform, false);
    var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, gallery);
    instance.transform.SetParent(visual.transform, false);
    foreach (var renderer in instance.GetComponentsInChildren<Renderer>(true))
    {
        var original = renderer.sharedMaterials;
        var replacements = new Material[original.Length];
        for (int j = 0; j < original.Length; j++)
        {
            var src = original[j];
            var key = src != null ? src.name : "Fallback";
            if (!materialCache.TryGetValue(key, out var material))
            {
                var safe = new string(key.Select(c => char.IsLetterOrDigit(c) || c == '_' ? c : '_').ToArray());
                var materialPath = artRoot + "/Materials/" + safe + ".mat";
                material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                {
                    material = new Material(shader) { name = key };
                    if (src != null)
                    {
                        var color = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor") : src.HasProperty("_Color") ? src.color : Color.white;
                        material.SetColor("_BaseColor", color);
                        var texture = src.mainTexture;
                        if (texture != null) material.SetTexture("_BaseMap", texture);
                    }
                    material.SetFloat("_Smoothness", key.Contains("glass") ? .65f : .3f);
                    AssetDatabase.CreateAsset(material, materialPath);
                }
                materialCache[key] = material;
            }
            if (key.StartsWith("CH_A_Project_"))
            {
                var direction = key.Substring("CH_A_Project_".Length).Split('.')[0];
                var projectedTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(artRoot + "/Textures/CH_Base_A_v02_" + direction + ".jpg");
                if (projectedTexture == null) throw new InvalidOperationException("Missing reference texture: " + key);
                material.SetColor("_BaseColor", Color.white);
                material.SetTexture("_BaseMap", projectedTexture);
                EditorUtility.SetDirty(material);
            }
            replacements[j] = material;
        }
        renderer.sharedMaterials = replacements;
    }
    var prefabPath = artRoot + "/Prefabs/" + name + ".prefab";
    var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
    if (prefab == null) throw new InvalidOperationException("Prefab save failed: " + prefabPath);
    var renderers = root.GetComponentsInChildren<Renderer>(true);
    var hasBounds = false;
    var bounds = new Bounds();
    foreach (var r in renderers.Where(r => r.enabled && r.gameObject.activeInHierarchy))
    {
        if (!hasBounds) { bounds = r.bounds; hasBounds = true; } else bounds.Encapsulate(r.bounds);
    }
    var largest = hasBounds ? Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z) : 1f;
    var galleryScale = largest > 2.5f ? 2.5f / largest : 1f;
    root.transform.localScale = Vector3.one * galleryScale;
    root.transform.position = new Vector3((i % 8) * 4f, hasBounds ? -bounds.min.y * galleryScale : 0f, (i / 8) * 4f);
    results.Add(new { id = name, modelPath = path, prefabPath, rendererCount = renderers.Length,
        skinnedRendererCount = root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length,
        importedAnimationClips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().Count(c => !c.name.StartsWith("__preview__")),
        visualRoot = prefab.transform.Find("VisualRoot") != null,
        missingMaterials = renderers.Sum(r => r.sharedMaterials.Count(m => m == null)),
        sourceBounds = new[] { bounds.size.x, bounds.size.y, bounds.size.z } });
}
foreach (var path in Directory.GetFiles(artRoot + "/UI", "*.png"))
{
    var importer = AssetImporter.GetAtPath(path.Replace('\\', '/')) as TextureImporter;
    if (importer != null) { importer.textureType = TextureImporterType.Sprite; importer.alphaIsTransparency = true; importer.mipmapEnabled = false; importer.SaveAndReimport(); }
}
var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
floor.name = "GalleryFloor"; floor.transform.position = new Vector3(14f, -.12f, 10f); floor.transform.localScale = new Vector3(35f, .2f, 27f);
var floorMatPath = artRoot + "/Materials/GalleryFloor.mat";
var floorMat = AssetDatabase.LoadAssetAtPath<Material>(floorMatPath);
if (floorMat == null) { floorMat = new Material(shader); floorMat.SetColor("_BaseColor", new Color(.16f,.2f,.25f)); AssetDatabase.CreateAsset(floorMat, floorMatPath); }
floor.GetComponent<Renderer>().sharedMaterial = floorMat;
var lightGO = new GameObject("GalleryLight");var light = lightGO.AddComponent<Light>();light.type = LightType.Directional;light.intensity=2f;lightGO.transform.rotation=Quaternion.Euler(45,-30,0);
var cameraGO = new GameObject("GalleryCamera");var camera=cameraGO.AddComponent<Camera>();cameraGO.tag="MainCamera";camera.orthographic=true;camera.orthographicSize=20f;camera.nearClipPlane=.1f;camera.farClipPlane=150f;camera.backgroundColor=new Color(.12f,.16f,.21f);camera.clearFlags=CameraClearFlags.SolidColor;
cameraGO.transform.position=new Vector3(38,35,-25);cameraGO.transform.LookAt(new Vector3(14,0,10));
RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.6f,.65f,.7f);
AssetDatabase.SaveAssets();
var galleryPath=artRoot+"/Scenes/ArtGallery.unity";
if (!EditorSceneManager.SaveScene(gallery,galleryPath)) throw new InvalidOperationException("Gallery scene save failed.");
SceneManager.SetActiveScene(sourceScene);EditorSceneManager.CloseScene(gallery,true);
return new { modelCount = modelPaths.Length, prefabCount = results.Count, galleryPath, materials = materialCache.Count, assets = results };
