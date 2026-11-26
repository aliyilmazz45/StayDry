using System;
namespace StayDry.Input
{
    public sealed class SwipeGestureState
    {
        private readonly double threshold;
        private int? owner;
        private double startX,startY;
        private bool fired;
        public SwipeGestureState(double threshold){if(double.IsNaN(threshold)||double.IsInfinity(threshold)||threshold<=0)throw new ArgumentOutOfRangeException(nameof(threshold));this.threshold=threshold;}
        private static void Finite(double x,double y){if(double.IsNaN(x)||double.IsInfinity(x)||double.IsNaN(y)||double.IsInfinity(y))throw new ArgumentOutOfRangeException();}
        public bool Begin(int pointer,double x,double y){Finite(x,y);if(owner.HasValue)return false;owner=pointer;startX=x;startY=y;fired=false;return true;}
        public bool Move(int pointer,double x,double y,out int direction)
        {
            Finite(x,y);direction=0;if(owner!=pointer||fired)return false;double dx=x-startX,dy=y-startY;if(Math.Abs(dx)<threshold||Math.Abs(dx)<Math.Abs(dy)*1.3)return false;fired=true;direction=Math.Sign(dx);return true;
        }
        public void End(int pointer){if(owner==pointer)Reset();}
        public void Reset(){owner=null;fired=false;}
    }
}
