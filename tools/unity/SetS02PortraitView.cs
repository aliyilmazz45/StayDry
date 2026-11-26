using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
var assembly=typeof(EditorWindow).Assembly;
var gameView=assembly.GetType("UnityEditor.GameView");var window=EditorWindow.GetWindow(gameView);
var selected=gameView.GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
SessionState.SetInt("StayDry.S02.PreviousView",(int)selected.GetValue(window));
var sizesType=assembly.GetType("UnityEditor.GameViewSizes");var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizesType);var sizes=singleton.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
var groupType=assembly.GetType("UnityEditor.GameViewSizeGroupType");var group=sizesType.GetMethod("GetGroup").Invoke(sizes,new[]{Enum.Parse(groupType,"Standalone")});
int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);int index=-1;
var get=group.GetType().GetMethod("GetGameViewSize");
for(int i=0;i<count;i++)
{
 var size=get.Invoke(group,new object[]{i});var t=size.GetType();
 if((int)t.GetProperty("width").GetValue(size)==540 && (int)t.GetProperty("height").GetValue(size)==960){index=i;break;}
}
if(index<0)
{
 var sizeType=assembly.GetType("UnityEditor.GameViewSize");var typeEnum=assembly.GetType("UnityEditor.GameViewSizeType");
 var size=Activator.CreateInstance(sizeType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new object[]{Enum.Parse(typeEnum,"FixedResolution"),540,960,"StayDry S02 Portrait"},null);
 group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});index=count;
}
selected.SetValue(window,index);window.Repaint();
return new {width=540,height=960,index};
