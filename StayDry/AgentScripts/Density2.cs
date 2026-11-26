using StayDry.Splash;
using System.Linq;
public static class Density2
{
 public static string All(){var sb=new System.Text.StringBuilder();foreach(var s in new[]{1,7,42,1234})sb.AppendLine(Density.Trace(s));return sb.ToString();}
}
