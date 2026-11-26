using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using StayDry.Presentation;
var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Visuals/RunnerOutfit0.prefab");var instance=(GameObject)PrefabUtility.InstantiatePrefab(prefab);try{instance.GetComponent<CharacterVisualBindings>().Sample(CharacterPose.Idle,0);return string.Join("; ",instance.GetComponentsInChildren<Transform>(true).Where(t=>t.name.Contains("Leg")||t.name.Contains("Foot")||t.name.Contains("Hips")||t.name.Contains("Shin")||t.name.Contains("Thigh")||t.name.Contains("Pelvis")).Select(t=>t.name+"="+t.position.ToString("F4")));}finally{UnityEngine.Object.DestroyImmediate(instance);}
