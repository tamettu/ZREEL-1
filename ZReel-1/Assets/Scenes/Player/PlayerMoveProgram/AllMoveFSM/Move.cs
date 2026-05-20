using UnityEngine;


public class MoveState : BaseGroundState
{
    public MoveState(PlayerHeader owner) : base(owner) {}
    public override void Enter()
    {
        
    }
    public override void Update(float dt)
    {
        base.Update(dt); 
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
        owner.SetRBVelocity(new Vector3(owner.V3.x * owner.PSpeed,
                                        owner.RB.velocity.y,
                                        owner.V3.z * owner.PSpeed));
    }
    public override void Exit()
    {
        owner.SetV3(new Vector3(0,0,0));
        if(owner.RB.velocity.y == 0)
        {
            owner.SetGroundHigh(owner.transform.position.y);
        }
        
    }
}

