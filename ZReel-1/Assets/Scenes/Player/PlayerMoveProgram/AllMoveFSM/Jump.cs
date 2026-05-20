using MoveFSM;
using UnityEngine;

public class JumpState : BaseState<PlayerHeader>
{
    public JumpState(PlayerHeader owner) : base(owner) {}
    float jumpedTime = 0;
    public override void Enter()
    {
        if(Time.time - jumpedTime > owner.PJumpCD || jumpedTime == 0)
        {
            jumpedTime = Time.time;
        }
        else return;
        owner.SetRBVelocity(new Vector3(owner.RB.velocity.x, 
                                owner.PJumpHigh,
                                owner.RB.velocity.z));
    }
    public override void Update(float dt)
    {
        jumpedTime += dt;
        
        if(owner.RB.velocity.y <= owner.PJumpHigh * 0.7)
        {
            owner.Fsm.ChangeState(owner.IdleState);
        }
        
    }

    public override void Exit() {}
}

