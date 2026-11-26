using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace StayDry.EditorTools
{
 [InitializeOnLoad] public static class PortraitPreview
 {
  static PortraitPreview(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode&&UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="RunLoop")EditorApplication.delayCall+=Apply;};}
  [MenuItem("StayDry/Portrait Game Preview")]
  public static void Apply()
  {
   var assembly=typeof(EditorWindow).Assembly;var type=assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(type);var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
   var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);var sizes=singleton.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);var groupType=type.GetProperty("currentSizeGroupType",flags).GetValue(window);var group=sizesType.GetMethod("GetGroup").Invoke(sizes,new[]{groupType});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var get=group.GetType().GetMethod("GetGameViewSize");int index=-1;
   for(int i=0;i<count;i++){var size=get.Invoke(group,new object[]{i});var t=size.GetType();if((int)t.GetProperty("width").GetValue(size)==540&&(int)t.GetProperty("height").GetValue(size)==960){index=i;break;}}
   if(index<0){var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");var size=Activator.CreateInstance(sizeType,flags,null,new object[]{Enum.Parse(kind,"FixedResolution"),540,960,"StayDry Portrait"},null);group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});index=count;}
   type.GetProperty("selectedSizeIndex",flags).SetValue(window,index);window.Repaint();
  }
 }
}
