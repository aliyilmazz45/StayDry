using System;
using UnityEngine;
namespace StayDry.Presentation
{
 /// <summary>Cosmetic foot trajectory in metres, driven solely by the runner's logical distance.</summary>
 public static class CharacterStrideRules
 {
  public const double CycleMetres=1.8,StanceFraction=.42,SwingHeight=.22;
  public static double Phase(double distance,int side,double cycle)
  {
   if(double.IsNaN(distance)||double.IsInfinity(distance)||cycle<=0||double.IsNaN(cycle)||double.IsInfinity(cycle))return 0;
   double p=distance/cycle+(side==0?0:.5);return p-Math.Floor(p);
  }
  public static bool IsStance(double distance,int side,double cycle,double stance)=>Phase(distance,side,cycle)<stance;
  public static Vector3 FootOffset(double distance,int side,double cycle,double stance,double lift)
  {
   if(cycle<=0||double.IsNaN(cycle)||double.IsInfinity(cycle))return Vector3.zero;
   stance=Math.Max(.1,Math.Min(.8,stance));lift=double.IsNaN(lift)||double.IsInfinity(lift)?0:Math.Max(0,lift);
   double p=Phase(distance,side,cycle),z=cycle*(stance*.5-p),y=0;
   if(p>=stance){double u=(p-stance)/(1-stance),smooth=u*u*(3-2*u);z=cycle*stance*(smooth-.5);y=lift*Math.Pow(Math.Sin(Math.PI*u),2);}
   return new Vector3(0,(float)y,(float)z);
  }
 }
}
