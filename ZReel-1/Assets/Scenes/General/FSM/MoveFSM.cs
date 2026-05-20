using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

namespace MoveFSM
{
    public interface IState
    {
        void Enter(){}
        void Update(float dt){}
        void LateUpdate(float dt){}
        void FixedUpdate(float dt){}
        void Exit(){}
    }
    public interface IEntity
    {
        FSM Fsm{get;}
    }
    public class FSM
    {
        private IState _curState;
        public void ChangeState(IState newState)
        {
            if(_curState != null) _curState.Exit();
            _curState = newState;
            if(_curState != null) newState.Enter();
        }
        public void Update(float dt) => _curState?.Update(dt);
        public void LateUpdate(float dt) => _curState?.LateUpdate(dt);
        public void FixedUpdate(float dt) => _curState?.FixedUpdate(dt);
    }

    public abstract class BaseState<T> : IState where T : IEntity
    {
        protected T owner;
        public BaseState(T owner) => this.owner = owner;
        public abstract void Enter();
        public virtual void Update(float dt) {}
        public virtual void LateUpdate(float dt) {}
        public virtual void FixedUpdate(float dt) {}
        public abstract void Exit();
    }
}
