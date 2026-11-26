using StayDry.Run;
namespace StayDry.Presentation
{
 public enum CharacterPose { Idle,Run,StepLeft,StepRight,DoorExit,WetReaction,Defeat,Fan }
 public static class CharacterPoseRules
 {
  public static int OutfitIndex(int gearMask)=>new[]{0,2,3,6,1,4,5,7}[gearMask&7];
  public static CharacterPose Resolve(RunState phase,int laneDirection,bool impact)
  {
   if(phase==RunState.Entering)return CharacterPose.DoorExit;if(phase==RunState.Fan)return CharacterPose.Fan;if(phase==RunState.Lost||phase==RunState.Results)return CharacterPose.Defeat;
   if(phase!=RunState.Running)return CharacterPose.Idle;if(impact)return CharacterPose.WetReaction;if(laneDirection<0)return CharacterPose.StepLeft;if(laneDirection>0)return CharacterPose.StepRight;return CharacterPose.Run;
  }
 }
}
