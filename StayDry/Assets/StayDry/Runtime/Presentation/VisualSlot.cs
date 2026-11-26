using System;
using UnityEngine;

namespace StayDry.Presentation
{
    /// <summary>Swaps presentation only; never owns collider, movement or gameplay anchors.</summary>
    [DisallowMultipleComponent]
    public sealed class VisualSlot : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField] private GameObject visualPrefab;
        [SerializeField] private GameObject currentVisual;
        [SerializeField] private Vector3 localPosition;
        [SerializeField] private Vector3 localEulerAngles;
        [SerializeField] private Vector3 localScale=Vector3.one;
        private Animator[] animators=Array.Empty<Animator>();
        public Transform Root=>visualRoot;
        public GameObject CurrentVisual=>currentVisual;
        public event Action Changed;

        private void Awake()
        {
            if(currentVisual==null&&visualPrefab!=null)Replace(visualPrefab);
            else RefreshAnimators();
        }

        public void Replace(GameObject prefab)
        {
            if(visualRoot==null)throw new InvalidOperationException("Assign the stable VisualRoot transform.");
            if(currentVisual!=null)
            {
                currentVisual.SetActive(false);
                if(Application.isPlaying)Destroy(currentVisual);else DestroyImmediate(currentVisual);
            }
            visualPrefab=prefab;
            currentVisual=prefab==null?null:Instantiate(prefab,visualRoot,false);
            if(currentVisual!=null)
            {
                currentVisual.transform.localPosition=localPosition;
                currentVisual.transform.localEulerAngles=localEulerAngles;
                currentVisual.transform.localScale=localScale;
            }
            RefreshAnimators();Changed?.Invoke();
        }

        private void RefreshAnimators()
        {
            animators=currentVisual==null?Array.Empty<Animator>():currentVisual.GetComponentsInChildren<Animator>(true);
            foreach(var animator in animators)animator.applyRootMotion=false;
        }

        public void SetAnimationPlaying(bool playing)
        {
            foreach(var animator in animators)if(animator!=null){animator.applyRootMotion=false;animator.speed=playing?1:0;}
        }
    }
}
