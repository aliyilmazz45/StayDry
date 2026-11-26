using StayDry.Run;
using StayDry.Runner;
using UnityEngine;

namespace StayDry.Input
{
    [DefaultExecutionOrder(-150)]
    public sealed class RunInputRouter : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private bool swipeMode;
        public bool SwipeMode=>swipeMode;
        private readonly InputOwnershipState state=new InputOwnershipState();
        public InputOwnershipState State=>state;
        public event System.Action InputsReset;

        private void OnEnable()
        {
            if(session==null)return;
            session.Session.StateChanged+=OnStateChanged;session.Session.RunStarted+=OnRunStarted;
            OnStateChanged(session.Session.State);
        }
        private void OnDisable()
        {
            if(session!=null){session.Session.StateChanged-=OnStateChanged;session.Session.RunStarted-=OnRunStarted;}
            state.SetActive(false);ApplyZero();InputsReset?.Invoke();
        }
        private void Update(){if(runner!=null)runner.SetMoveInput(swipeMode?Vector2.zero:new Vector2((float)state.MoveX,(float)state.MoveY));}
        private void OnStateChanged(RunState value){state.SetActive(value==RunState.Running);ApplyZero();InputsReset?.Invoke();}
        private void OnRunStarted(System.Guid id)=>ResetInputs();
        public void ResetInputs(){state.Reset();ApplyZero();InputsReset?.Invoke();}
        public void SetKeyboardInput(Vector2 move,float umbrella)=>state.SetKeyboard(swipeMode?0:move.x,swipeMode?0:move.y,umbrella);
        public bool RequestLaneStep(int direction,int? pointer=null)
        {
            if(!swipeMode||!state.Active||runner==null)return false;
            if(pointer.HasValue?!state.Owns(InputChannel.Movement,pointer.Value):state.HasPointer(InputChannel.Movement))return false;
            return runner.RequestLaneStep(direction);
        }
        public void ClearKeyboard()=>state.ClearKeyboard();
        public void CancelSwipeInput(){state.Cancel(InputChannel.Movement);if(runner!=null)runner.CancelLaneSteps();}
        private void ApplyZero(){if(runner!=null){runner.SetMoveInput(Vector2.zero);runner.CancelLaneSteps();}}
        private void OnApplicationFocus(bool focus){if(!focus)ResetInputs();}
        private void OnApplicationPause(bool paused){if(paused)ResetInputs();}
    }
}
