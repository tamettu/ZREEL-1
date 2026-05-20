using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoveFSM;
using FSM = MoveFSM.FSM;

public class IdleState : BaseState<PlayerMoveHead>
{
    public IdleState(PlayerMoveHead owner) : base(owner) {}
    public override void Enter()
    {
        
    }
    public override void Update(float dt)
    {
        if(Input.GetAxis("Horizontal") != 0 && Input.GetAxis("Vertical") != 0)
        {
            owner.Fsm.ChangeState(owner.MoveState);
        }
    }
    public override void Exit()
    {
        
    }
}

