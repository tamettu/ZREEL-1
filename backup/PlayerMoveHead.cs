using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using MoveFSM;
using System;
public class PlayerMoveHead : MonoBehaviour, MoveFSM.IEntity
{
    #region property
    [SerializeField] private float pSpeed = 5f;
    public float PSpeed => pSpeed;
    #endregion

    #region Init Unity things
    public Rigidbody RB{get; private set;}
    public void SetRBVelocity(Vector3 newV3)
    {
        RB.velocity = newV3;
    }
    public Vector3 V3{get; private set;}
    public void SetV3(Vector3 newV3)
    {
        V3 = newV3;
    }
    
    #endregion

    #region Init All FSM
    public FSM Fsm { get; private set; } // 假設您的狀態機類別叫 FSM
    public IdleState IdleState { get; private set; }
    public MoveState MoveState { get; private set; }
    #endregion

    // Start is called before the first frame update
    void Awake()
    {
        Fsm = new FSM(); 
        IdleState = new IdleState(this);
        MoveState = new MoveState(this);  
    }
    void Start()
    {
        Fsm.ChangeState(IdleState);
    }

    // Update is called once per frame
    void Update()
    {
        Fsm.Update(Time.deltaTime);
    }
    void FixedUpdate()
    {
      Fsm.FixedUpdate(Time.deltaTime);  
    }
    void LateUpdate()
    {
      Fsm.LateUpdate(Time.deltaTime);  
    }
}
