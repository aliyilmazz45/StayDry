using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Equipment;
using StayDry.Input;
var view=UnityEngine.Object.FindAnyObjectByType<BoostPreparationView>();var b=UnityEngine.Object.FindAnyObjectByType<RunBoostController>();b.OpenPreparation();typeof(BoostPreparationView).GetMethod("Update",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(view,null);Canvas.ForceUpdateCanvases();var so=new SerializedObject(view);var card=(RectTransform)so.FindProperty("card").objectReferenceValue;var safe=Screen.safeArea;var corners=new Vector3[4];card.GetWorldCorners(corners);
void Check(bool value,string note){if(!value)throw new Exception(note);}
Check(corners[0].x>=safe.xMin-1&&corners[2].x<=safe.xMax+1&&corners[0].y>=safe.yMin-1&&corners[2].y<=safe.yMax+1,"Preparation card outside safe area");
float minimumText=999;foreach(var text in card.GetComponentsInChildren<UnityEngine.UI.Text>()){if(!text.gameObject.activeInHierarchy)continue;Check(text.preferredHeight<=text.rectTransform.rect.height+1,"Text height: "+text.name);minimumText=Math.Min(minimumText,text.fontSize*text.canvas.scaleFactor*card.localScale.x);}
Check(minimumText>=10,"Unreadable scaled text");
var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var center=RectTransformUtility.WorldToScreenPoint(null,bar.Area.TransformPoint(Vector3.zero));var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current){position=center},hits);Check(hits.Count>0&&hits[0].gameObject.GetComponentInParent<BoostPreparationView>()==view,"Menu must block underlying bar");
return new{width=Screen.width,height=Screen.height,cardInsideSafeArea=true,allTextFits=true,minimumTextPixels=minimumText,blocksGameInput=true,selectedMask=b.Selection.Mask,startInteractable=((UnityEngine.UI.Button)so.FindProperty("startButton").objectReferenceValue).interactable};
