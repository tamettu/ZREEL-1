using UnityEngine;

public class IdleState : BaseGroundState
{
    public IdleState(PlayerHeader owner) : base(owner) {}
    public override void Enter()
    {
        owner.SetRBVelocity(new Vector3(0f, owner.RB.velocity.y, 0f));
    }
    public override void Update(float dt)
    {
        base.Update(dt); 
        if(Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            owner.Fsm.ChangeState(owner.MoveState);
        }
    }
    public override void Exit() {}
}

