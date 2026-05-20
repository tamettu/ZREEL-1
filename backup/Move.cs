using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoveFSM;
using FSM = MoveFSM.FSM;

public class MoveState : BaseState<PlayerMoveHead>
{
    public MoveState(PlayerMoveHead owner) : base(owner) {}
    public override void Enter()
    {
        
    }
    public override void Update(float dt)
    {
        float hor = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");
        if(hor == 0 && ver == 0)
        {
            owner.Fsm.ChangeState(owner.IdleState);
        }
        else owner.SetV3(new Vector3(hor, 0f, ver).normalized);
        
    }
    public override void FixedUpdate(float dt)
    {
        owner.SetRBVelocity(new Vector3(owner.V3.x * owner.PSpeed, owner.RB.velocity.y, owner.V3.z * owner.PSpeed));
    }
    public override void Exit()
    {
        owner.SetV3(new Vector3(0,0,0));
    }
}

