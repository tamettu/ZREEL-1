using MoveFSM;
using UnityEngine;
public abstract class BaseGroundState : BaseState<PlayerHeader>
    {
        public BaseGroundState(PlayerHeader owner) : base(owner) {}
        public abstract override void Enter();
        public override void Update(float dt)
        {
            if (Input.GetKeyDown(KeyCode.Space) && owner.transform.position.y <= owner.GroundHigh + owner.PJumpMaxHigh)
            {
                owner.Fsm.ChangeState(owner.JumpState);
            }
        }
        public override void LateUpdate(float dt) {}
        public override void FixedUpdate(float dt) {}
        public abstract override void Exit();
    }