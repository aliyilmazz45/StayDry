using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using StayDry.Input;
if(!Application.isPlaying)throw new InvalidOperationException("Play Mode required for real Canvas geometry.");
Canvas.ForceUpdateCanvases();
var move=UnityEngine.Object.FindAnyObjectByType<TouchMovementControl>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();
Rect ScreenRect(RectTransform t)
{
 var corners=new Vector3[4];t.GetWorldCorners(corners);var points=corners.Select(p=>RectTransformUtility.WorldToScreenPoint(null,p)).ToArray();
 return Rect.MinMaxRect(points.Min(p=>p.x),points.Min(p=>p.y),points.Max(p=>p.x),points.Max(p=>p.y));
}
string Hit(Rect r)
{
 var data=new PointerEventData(EventSystem.current){position=r.center};var hits=new List<RaycastResult>();EventSystem.current.RaycastAll(data,hits);return hits.Count>0?hits[0].gameObject.name:"NONE";
}
var a=ScreenRect(move.Area);var b=ScreenRect(bar.Area);var safe=Screen.safeArea;
bool Inside(Rect r)=>r.xMin>=safe.xMin-.5f&&r.xMax<=safe.xMax+.5f&&r.yMin>=safe.yMin-.5f&&r.yMax<=safe.yMax+.5f;
var result=new{width=Screen.width,height=Screen.height,movement=new[]{a.x,a.y,a.width,a.height},bar=new[]{b.x,b.y,b.width,b.height},left=a.xMax<=safe.center.x+.5f&&b.xMax<=safe.center.x+.5f,nonOverlapping=!a.Overlaps(b),insideSafeArea=Inside(a)&&Inside(b),movementHit=Hit(a),barHit=Hit(b)};
if(!result.left||!result.nonOverlapping||!result.insideSafeArea||result.movementHit!=move.gameObject.name||result.barHit!=bar.gameObject.name)throw new InvalidOperationException("Control layout or Canvas raycast mismatch: "+result);
return result;
