using System;
using System.Linq;
using UnityEngine;
using StayDry.Traffic;
using StayDry.Input;
Canvas.ForceUpdateCanvases();var warning=UnityEngine.Object.FindAnyObjectByType<EncounterWarningView>();var text=warning.GetComponentInChildren<UnityEngine.UI.Text>();
var corners=new Vector3[4];text.rectTransform.GetWorldCorners(corners);var bounds=new Rect(corners[0].x,corners[0].y,corners[2].x-corners[0].x,corners[2].y-corners[0].y);
bool raycastFree=warning.GetComponentsInChildren<UnityEngine.UI.Graphic>().All(g=>!g.raycastTarget);bool textFits=text.preferredHeight<=text.rectTransform.rect.height+.5f;
if(!warning.CanPresent||!raycastFree||!textFits)throw new Exception("Warning layout failed: "+Screen.width+"x"+Screen.height+" present="+warning.CanPresent+" fits="+textFits);
var move=UnityEngine.Object.FindAnyObjectByType<TouchMovementControl>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();
Rect Box(RectTransform rect){rect.GetWorldCorners(corners);return new Rect(corners[0].x,corners[0].y,corners[2].x-corners[0].x,corners[2].y-corners[0].y);}
if(bounds.Overlaps(Box(move.Area))||bounds.Overlaps(Box(bar.Area)))throw new Exception("Warning overlaps left input");
return new{width=Screen.width,height=Screen.height,warning=warning.CanPresent,bounds=new[]{bounds.x,bounds.y,bounds.width,bounds.height},fontPixels=text.fontSize*text.canvas.scaleFactor,preferredHeight=text.preferredHeight,availableHeight=text.rectTransform.rect.height,textFits,raycastFree,controlsUnobstructed=true};
