using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.EventSystems;
using StayDry.Run;
var view=UnityEngine.Object.FindAnyObjectByType<RunContinueView>();typeof(RunContinueView).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(view,null);Canvas.ForceUpdateCanvases();var so=new SerializedObject(view);var flow=UnityEngine.Object.FindAnyObjectByType<RunContinueController>();bool fan=flow.FanActive;var panel=(GameObject)so.FindProperty(fan?"fanPanel":"choice").objectReferenceValue;var card=(RectTransform)so.FindProperty(fan?"fanCard":"card").objectReferenceValue;var c=new Vector3[4];card.GetWorldCorners(c);var safe=Screen.safeArea;if(c[0].x<safe.xMin-1||c[0].y<safe.yMin-1||c[2].x>safe.xMax+1||c[2].y>safe.yMax+1)throw new Exception("Continue card outside safe area");foreach(var t in panel.GetComponentsInChildren<UnityEngine.UI.Text>())if(t.gameObject.activeInHierarchy&&t.preferredHeight>t.rectTransform.rect.height+1)throw new Exception("Continue text clipped "+t.name);return new{width=Screen.width,height=Screen.height,fan,insideSafeArea=true,textFits=true};
