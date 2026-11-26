using System;

namespace StayDry.Input
{
    /// <summary>Independent pointer ownership and per-channel keyboard/touch arbitration.</summary>
    public sealed class InputOwnershipState
    {
        private int? movementPointer,umbrellaPointer;
        private double touchX,touchY,touchUmbrella,keyX,keyY,keyUmbrella;
        private bool keyboardArmed;
        public bool Active { get; private set; }
        public double MoveX=>!Active?0:movementPointer.HasValue?touchX:keyX;
        public double MoveY=>!Active?0:movementPointer.HasValue?touchY:keyY;
        public double UmbrellaAxis=>!Active?0:DeadZone(umbrellaPointer.HasValue?touchUmbrella:keyUmbrella,.15);
        public int UmbrellaSide { get; private set; }
        public bool HasPointer(InputChannel channel)=>Owner(channel).HasValue;
        public bool Owns(InputChannel channel,int pointer)=>Owner(channel)==pointer;

        public void SetActive(bool active){Active=active;Reset();}
        public void Reset()
        {
            movementPointer=umbrellaPointer=null;touchX=touchY=touchUmbrella=keyX=keyY=keyUmbrella=0;
            keyboardArmed=false;UmbrellaSide=0;
        }
        public bool Capture(InputChannel channel,int pointer)
        {
            if(!Active)return false;
            if(Owns(channel,pointer))return true;
            if(HasPointer(channel)||movementPointer==pointer||umbrellaPointer==pointer)return false;
            if(channel==InputChannel.Movement){movementPointer=pointer;touchX=touchY=0;}
            else {umbrellaPointer=pointer;touchUmbrella=0;UpdateSide();}
            return true;
        }
        public bool MovePointer(int pointer,double x,double y)
        {
            if(!Active||!Owns(InputChannel.Movement,pointer))return false;
            Normalize(ref x,ref y);touchX=x;touchY=y;return true;
        }
        public bool AimPointer(int pointer,double axis)
        {
            if(!Active||!Owns(InputChannel.Umbrella,pointer))return false;
            touchUmbrella=Clamp(axis);UpdateSide();return true;
        }
        public bool Release(InputChannel channel,int pointer)
        {
            if(!Owns(channel,pointer))return false;
            Cancel(channel);return true;
        }
        public void Cancel(InputChannel channel)
        {
            if(channel==InputChannel.Movement){movementPointer=null;touchX=touchY=0;}
            else {umbrellaPointer=null;touchUmbrella=0;UpdateSide();}
        }
        public void ClearKeyboard(){keyX=keyY=keyUmbrella=0;keyboardArmed=false;UpdateSide();}
        public void SetKeyboard(double x,double y,double umbrella)
        {
            if(!Active)return;
            Normalize(ref x,ref y);umbrella=Clamp(umbrella);
            if(!keyboardArmed)
            {
                if(x==0&&y==0&&Math.Abs(umbrella)<=.15)keyboardArmed=true;
                return;
            }
            keyX=x;keyY=y;keyUmbrella=umbrella;UpdateSide();
        }
        private int? Owner(InputChannel channel)=>channel==InputChannel.Movement?movementPointer:umbrellaPointer;
        private void UpdateSide()
        {
            double u=UmbrellaAxis;
            if(UmbrellaSide!=0&&(u*UmbrellaSide<=0||Math.Abs(u)<=.25))UmbrellaSide=0;
            if(UmbrellaSide==0&&Math.Abs(u)>=.35)UmbrellaSide=Math.Sign(u);
        }
        private static double DeadZone(double x,double threshold)=>Math.Abs(x)<=threshold?0:x;
        private static double Clamp(double x)
        {
            if(double.IsNaN(x)||double.IsInfinity(x))throw new ArgumentOutOfRangeException(nameof(x));
            return Math.Max(-1,Math.Min(1,x));
        }
        private static void Normalize(ref double x,ref double y)
        {
            if(double.IsNaN(x)||double.IsInfinity(x)||double.IsNaN(y)||double.IsInfinity(y))throw new ArgumentOutOfRangeException(nameof(x));
            double scale=Math.Max(Math.Abs(x),Math.Abs(y));if(scale>1){x/=scale;y/=scale;}
            double length=Math.Sqrt(x*x+y*y);
            if(length<=.18){x=y=0;return;}
            if(length>1){x/=length;y/=length;}
        }
    }
}
