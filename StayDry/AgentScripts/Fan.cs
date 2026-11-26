using UnityEngine;
using UnityEditor;
public static class FanBuild
{
 const string FanPath="Assets/StayDry/Prefabs/FanPresentation.prefab",FeedbackPath="Assets/StayDry/Prefabs/RunFeedbackRoot.prefab";
 public static string Build()
 {
  var log=new System.Text.StringBuilder();
  var root=PrefabUtility.LoadPrefabContents(FanPath);
  try
  {
   var clone=root.transform.Find("VisualRoot/IT03_Fan(Clone)");
   if(clone==null)return "clone missing";
   if(PrefabUtility.IsPartOfPrefabInstance(clone.gameObject)){PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(clone.gameObject),PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);log.Append("unpacked;");}
   clone=root.transform.Find("VisualRoot/IT03_Fan(Clone)");
   var model=clone.Find("VisualRoot/IT03_Fan");
   // 2026-11-26b: ~2.2x bigger (about 1.5 m tall, rotor centre ~1.3 m) so it reads clearly and blows at chest height.
   clone.localScale=Vector3.one*2f;clone.localPosition=Vector3.zero;
   var rotor=model.Find("Rotor");
   if(rotor==null){rotor=new GameObject("Rotor").transform;rotor.SetParent(model,false);rotor.localPosition=new Vector3(0,.66f,.07f);rotor.localRotation=Quaternion.identity;}
   foreach(var n in new[]{"FanBlade_0","FanBlade_1","FanBlade_2","FanHub"}){var t=model.Find(n);if(t!=null)t.SetParent(rotor,true);}
   var rig=root.GetComponent<StayDry.Run.FanRig>();if(rig==null)rig=root.AddComponent<StayDry.Run.FanRig>();
   var so=new SerializedObject(rig);so.FindProperty("rotor").objectReferenceValue=rotor;so.ApplyModifiedPropertiesWithoutUndo();
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true))r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
   PrefabUtility.SaveAsPrefabAsset(root,FanPath);log.Append($"rotor children={rotor.childCount};");
  }
  finally{PrefabUtility.UnloadPrefabContents(root);}
  var fb=PrefabUtility.LoadPrefabContents(FeedbackPath);
  try
  {
   foreach(var ps in fb.GetComponentsInChildren<ParticleSystem>(true))
   {
    if(ps.name!="FanWind")continue;
    var m=ps.main;m.startSpeed=new ParticleSystem.MinMaxCurve(2.6f,3.4f);m.startLifetime=new ParticleSystem.MinMaxCurve(.8f,1.05f);m.startSize=new ParticleSystem.MinMaxCurve(.08f,.2f);
    var sh=ps.shape;sh.shapeType=ParticleSystemShapeType.Cone;sh.angle=9;sh.radius=.5f;sh.rotation=Vector3.zero;
    var e=ps.emission;e.rateOverTime=36;ps.transform.localRotation=Quaternion.identity;m.startColor=new Color(.55f,.8f,1f,1f);
    var pr=ps.GetComponent<ParticleSystemRenderer>();pr.renderMode=ParticleSystemRenderMode.Billboard;m.startSize=new ParticleSystem.MinMaxCurve(.38f,.6f);
    log.Append($"wind max={m.maxParticles};");
   }
   PrefabUtility.SaveAsPrefabAsset(fb,FeedbackPath);
  }
  finally{PrefabUtility.UnloadPrefabContents(fb);}
  return log.ToString();
 }
}
