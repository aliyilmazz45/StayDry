using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using StayDry.Presentation;

public static class RepairRunnerVisuals
{
    public static string Repair()
    {
        var rows = new List<string>();
        for (int i=0;i<8;i++)
        {
            string path=$"Assets/StayDry/Prefabs/Visuals/RunnerOutfitV2_{i}.prefab";
            var prefab=PrefabUtility.LoadPrefabContents(path);
            GameObject probe=null;
            try
            {
                probe=UnityEngine.Object.Instantiate(prefab);
                probe.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                probe.transform.localScale=Vector3.one;
                var binding=probe.GetComponent<CharacterVisualBindings>();
                var so=new SerializedObject(binding);
                so.FindProperty("groundOffset").floatValue=0;
                so.ApplyModifiedPropertiesWithoutUndo();
                binding.SetLean(0,0,0);
                float minimum=float.PositiveInfinity;
                var baked=new Mesh();
                try
                {
                    foreach(var pose in new[]{CharacterPose.Idle,CharacterPose.Run})
                    for(int sample=0;sample<120;sample++)
                    {
                        binding.Sample(pose,binding.Duration(pose)*sample/120.0);
                        foreach(var skin in probe.GetComponentsInChildren<SkinnedMeshRenderer>())
                        {
                            if(!skin.enabled)continue;
                            // Preserve the imported rig's scale compensation when baking.
                            skin.BakeMesh(baked,true);
                            foreach(var v in baked.vertices)
                                minimum=Mathf.Min(minimum,probe.transform.InverseTransformPoint(skin.transform.TransformPoint(v)).y);
                        }
                        foreach(var filter in probe.GetComponentsInChildren<MeshFilter>())
                        {
                            var renderer=filter.GetComponent<MeshRenderer>();
                            if(renderer==null||!renderer.enabled||filter.sharedMesh==null)continue;
                            foreach(var v in filter.sharedMesh.vertices)
                                minimum=Mathf.Min(minimum,probe.transform.InverseTransformPoint(filter.transform.TransformPoint(v)).y);
                        }
                    }
                }
                finally{UnityEngine.Object.DestroyImmediate(baked);}
                if(float.IsInfinity(minimum)||float.IsNaN(minimum))throw new Exception("Invalid sole measurement: "+path);
                if(minimum<-.15f)throw new Exception("Unexpected sole penetration; inspect rig scale before saving: "+minimum);
                var target=new SerializedObject(prefab.GetComponent<CharacterVisualBindings>());
                target.FindProperty("groundOffset").floatValue=Mathf.Max(0,.005f-minimum);
                var model=(GameObject)target.FindProperty("animationRoot").objectReferenceValue;
                var animator=model.GetComponent<Animator>();
                if(animator==null)animator=model.AddComponent<Animator>();
                animator.applyRootMotion=false;animator.enabled=false;animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                target.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(prefab,path);
                rows.Add($"outfit={i},minimum={minimum:R},offset={Mathf.Max(0,.005f-minimum):R}");
            }
            finally
            {
                if(probe!=null)UnityEngine.Object.DestroyImmediate(probe);
                PrefabUtility.UnloadPrefabContents(prefab);
            }
        }
        AssetDatabase.SaveAssets();
        string report=string.Join("\n",rows);
        Directory.CreateDirectory("Temp/AndroidFixReview");
        File.WriteAllText("Temp/AndroidFixReview/ground-measurements.txt",report);
        return report;
    }
}
