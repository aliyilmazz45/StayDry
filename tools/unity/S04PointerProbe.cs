using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEditor;
using StayDry.Input;
using StayDry.Run;
var router=UnityEngine.Object.FindAnyObjectByType<RunInputRouter>();var move=UnityEngine.Object.FindAnyObjectByType<TouchMovementControl>();var bar=UnityEngine.Object.FindAnyObjectByType<TouchUmbrellaControl>();var session=UnityEngine.Object.FindAnyObjectByType<RunSessionController>();
if(session.Session.State!=RunState.Running){session.RestartRun();session.CompleteEntry();}
PointerEventData Point(int id,RectTransform area,Vector2 offset)=>new PointerEventData(EventSystem.current){pointerId=id,button=PointerEventData.InputButton.Left,position=RectTransformUtility.WorldToScreenPoint(null,area.TransformPoint(area.rect.center+offset))};
var movement=Point(101,move.Area,new Vector2(-54,0));var umbrella=Point(102,bar.Area,new Vector2(83,0));
ExecuteEvents.Execute(move.gameObject,movement,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(bar.gameObject,umbrella,ExecuteEvents.pointerDownHandler);
router.SetKeyboardInput(Vector2.zero,0);
return new{moveX=router.State.MoveX,moveY=router.State.MoveY,umbrellaAxis=router.State.UmbrellaAxis,side=router.State.UmbrellaSide,movementOwned=router.State.Owns(InputChannel.Movement,101),umbrellaOwned=router.State.Owns(InputChannel.Umbrella,102)};
