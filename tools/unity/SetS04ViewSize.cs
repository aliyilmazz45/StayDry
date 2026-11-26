using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
int width=SessionState.GetInt("S04.Width",540),height=SessionState.GetInt("S04.Height",960);
var assembly=typeof(EditorWindow).Assembly;var type=assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(type);
var selected=type.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);var sizes=singleton.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizesType.GetMethod("GetGroup").Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);int index=-1;var get=group.GetType().GetMethod("GetGameViewSize");
for(int i=0;i<count;i++){var s=get.Invoke(group,new object[]{i});var t=s.GetType();if((int)t.GetProperty("width").GetValue(s)==width&&(int)t.GetProperty("height").GetValue(s)==height){index=i;break;}}
if(index<0)
{
 var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");
 var size=Activator.CreateInstance(sizeType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object[]{Enum.Parse(kind,"FixedResolution"),width,height,"StayDry S04 "+width+"x"+height},null);
 group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});index=count;
}
selected.SetValue(window,index);window.Repaint();return new{width,height,index};
