using System.Collections.Generic;
using StayDry.Health;
using UnityEngine;

namespace StayDry.Presentation
{
    /// <summary>URP Lit presentation adapter. Never changes shared materials or owns health.</summary>
    public sealed class CharacterWetnessView : MonoBehaviour
    {
        [SerializeField] private RunHealthController health;
        [SerializeField] private VisualSlot visual;
        [SerializeField,Range(0,1)] private float darkening=.3f;
        [SerializeField,Range(0,1)] private float wetSmoothness=.8f;
        private static readonly int BaseColor=Shader.PropertyToID("_BaseColor"),Smoothness=Shader.PropertyToID("_Smoothness");
        private readonly List<Binding> bindings=new List<Binding>();
        private MaterialPropertyBlock block;
        private struct Binding {public Renderer Renderer;public int Index;public Color Color;public float Smoothness;public bool HasSmoothness;}

        private void Awake()=>block=new MaterialPropertyBlock();
        private void OnEnable()
        {
            if(health!=null)health.Changed+=Refresh;
            if(visual!=null)visual.Changed+=Recache;
            Recache();
        }
        private void OnDisable()
        {
            if(health!=null)health.Changed-=Refresh;
            if(visual!=null)visual.Changed-=Recache;
            Apply(0);bindings.Clear();
        }
        private void Recache()
        {
            bindings.Clear();if(visual==null||visual.CurrentVisual==null)return;
            foreach(var renderer in visual.CurrentVisual.GetComponentsInChildren<Renderer>(true))
            {
                var materials=renderer.sharedMaterials;
                for(int i=0;i<materials.Length;i++)
                {
                    var material=materials[i];if(material==null||!material.HasProperty(BaseColor))continue;
                    bool smooth=material.HasProperty(Smoothness);
                    bindings.Add(new Binding{Renderer=renderer,Index=i,Color=material.GetColor(BaseColor),HasSmoothness=smooth,Smoothness=smooth?material.GetFloat(Smoothness):0});
                }
            }
            Refresh();
        }
        private void Refresh(){if(health!=null)Apply((float)health.State.Wetness01);}
        private void Apply(float wetness)
        {
            if(block==null)return;
            foreach(var binding in bindings)
            {
                if(binding.Renderer==null)continue;
                binding.Renderer.GetPropertyBlock(block,binding.Index);
                var color=binding.Color;float amount=1-darkening*wetness;color.r*=amount;color.g*=amount;color.b*=amount;
                block.SetColor(BaseColor,color);
                if(binding.HasSmoothness)block.SetFloat(Smoothness,Mathf.Lerp(binding.Smoothness,wetSmoothness,wetness));
                binding.Renderer.SetPropertyBlock(block,binding.Index);block.Clear();
            }
        }
    }
}
