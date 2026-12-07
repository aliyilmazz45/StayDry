using System;
using UnityEngine;
using StayDry.Presentation;
namespace StayDry.Splash
{
 /// <summary>Cosmetic water: the contact front remains authoritative in SplashWave.
 /// 2026-11-26: water is drawn as a projectile arc (launch at the wheel, apex over the walkway, landing exactly at the damage reach; 2026-11-26b: no visual overshoot past SplashRules reach);
 /// the arc's leading edge moves exactly with the physical front so the visual hit matches the damage moment.</summary>
 public sealed class SplashWaveView:MonoBehaviour
 {
  [SerializeField]private Transform shapeRoot;
  [SerializeField]private VisualSlot visual;
  [SerializeField]private Transform[] fragments;
  [SerializeField]private Material sheetMaterial;
  private SplashWave wave;private SplashWorldController world;
  private readonly Mesh[] sheets=new Mesh[3];private readonly Transform[] sheetRoots=new Transform[3];
  private readonly Vector3[] vertices=new Vector3[22];
  private const float InnerLaunchBack=.75f,OuterLaunchBack=3.55f,InnerStreamLength=1.7f,OuterStreamLength=3.8f;
  public int FragmentCount=>fragments==null?0:fragments.Length;
  public int SheetCount=>sheetRoots[0]==null?0:3;
  public static double VisualEndTime(SplashWave w)=>w.EmittedAt+Math.Max(.9,w.EndTime-w.EmittedAt+.55);
  public void Prewarm(){EnsureSheets();if(shapeRoot!=null)shapeRoot.gameObject.SetActive(false);}
  public void Initialize(SplashWave value,SplashWorldController owner){wave=value;world=owner;EnsureSheets();if(shapeRoot!=null)shapeRoot.gameObject.SetActive(false);}
  public void ResetForPool(){wave=null;world=null;if(shapeRoot!=null)shapeRoot.gameObject.SetActive(false);}
  private void EnsureSheets()
  {
   if(sheetRoots[0]!=null||sheetMaterial==null||shapeRoot==null)return;
   var tris=new int[120];for(int i=0;i<10;i++){int k=i*12,a=i*2;tris[k]=a;tris[k+1]=a+1;tris[k+2]=a+2;tris[k+3]=a+2;tris[k+4]=a+1;tris[k+5]=a+3;for(int j=0;j<6;j+=3){tris[k+6+j]=tris[k+j+2];tris[k+7+j]=tris[k+j+1];tris[k+8+j]=tris[k+j];}}
   for(int i=0;i<3;i++){var go=new GameObject("WaterCurtain"+i);go.transform.SetParent(shapeRoot,false);sheetRoots[i]=go.transform;var mesh=new Mesh{name="Pooled water arc"};mesh.MarkDynamic();mesh.vertices=vertices;mesh.triangles=tris;sheets[i]=mesh;go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=sheetMaterial;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;}
  }
  private void OnDestroy(){foreach(var mesh in sheets)if(mesh!=null)Destroy(mesh);}
  /// <summary>Arc height (m) at travelled distance d from the launch point.</summary>
  private static float Arc(float d,float range,float apex){float t=Mathf.Clamp01(d/range);return apex*4*t*(1-t)+.04f;}
  private void LateUpdate()
  {
   if(wave==null||world==null||shapeRoot==null)return;double age=world.ActiveSeconds-wave.EmittedAt,life=VisualEndTime(wave)-wave.EmittedAt;
   if(age<0||age>=life){shapeRoot.gameObject.SetActive(false);return;}
   shapeRoot.gameObject.SetActive(true);shapeRoot.localScale=Vector3.one;if(visual!=null&&visual.Root!=null)visual.Root.gameObject.SetActive(false);
   transform.position=new Vector3((float)(wave.SourceSide*SplashRules.WalkHalfWidth),.035f,(float)(wave.CenterZ-world.OriginDistance));
   float fade=1-Mathf.SmoothStep(0,1,(float)((age-life*.55)/(life*.45)));
   float fall=1-Mathf.SmoothStep(0,1,(float)((age-.22)/(life-.22)));
   int side=wave.SourceSide;
   bool outer=wave.Kind==VehicleKind.Minibus;
   float launchBack=outer?OuterLaunchBack:InnerLaunchBack;
   float streamLength=outer?OuterStreamLength:InnerStreamLength;
   float range=launchBack+(float)wave.Reach,apex=outer?1.65f:Mathf.Min(1.12f+.2f*(int)wave.Kind,.6f*range);
   // Leading edge = physical contact front (curb distance speed*age); it lands at the reach edge, never beyond.
   float head=Mathf.Min(range,launchBack+(float)(wave.Speed*age)),tail=Mathf.Max(0,head-streamLength*(1-.35f*fall));
   float rise=Mathf.SmoothStep(0,1,(float)(age/.08));
   for(int strip=0;strip<3;strip++)if(sheets[strip]!=null)
   {
    float length=(float)(2*wave.HalfLength/3)*.9f,centerZ=(strip-1)*(float)(2*wave.HalfLength/3);float lift=1+.07f*(strip-1);
    for(int j=0;j<=10;j++)
    {
     float u=j/10f,d=Mathf.Lerp(tail,head,u);float y=Arc(d,range,apex*lift)*rise;
     // The stream thins towards its tip; the sheet is tilted so it reads from the follow camera.
     float width=length*(.65f+.35f*Mathf.Sin(Mathf.PI*Mathf.Lerp(.15f,1,u)))*fade,thick=Mathf.Lerp(.36f,.14f,u)*fade;
     float x=-side*(d-launchBack)+.03f*Mathf.Sin(u*9+strip);
     vertices[j*2]=new Vector3(x,y+thick*.5f,centerZ-width*.5f);vertices[j*2+1]=new Vector3(x,Mathf.Max(.02f,y-thick*.5f),centerZ+width*.5f);
    }
    sheets[strip].vertices=vertices;sheets[strip].RecalculateBounds();
   }
   for(int i=0;i<FragmentCount;i++)
   {
    var drop=fragments[i];if(drop==null)continue;float f=(i%4+.5f)/4,h=Mathf.Sin(i*1.7f)*.5f+.5f;
    // Each droplet flies its own slightly shorter/longer arc, then lands and splashes down.
    float speedScale=.82f+.3f*f,own=Mathf.Min(range*(.8f+.2f*h),launchBack+(float)(wave.Speed*age)*speedScale);
    float y=Arc(own,range*(.8f+.2f*h),apex*(.8f+.4f*h))*rise;
    float z=(float)(((i/4+.5)/3-.5)*2*wave.HalfLength)+.12f*Mathf.Sin(i*2.7f)*(1+own);
    drop.localPosition=new Vector3(-side*(own-launchBack),Mathf.Max(.04f,y),z);
    float size=(.12f+(i%3)*.04f)*fade;drop.localScale=new Vector3(size,size*(1+fall*.65f),size);
   }
  }
 }
}
