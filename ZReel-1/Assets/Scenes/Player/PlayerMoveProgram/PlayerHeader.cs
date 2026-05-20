using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using MoveFSM;
using System;
public class PlayerHeader : MonoBehaviour, MoveFSM.IEntity
{
    #region property
    [SerializeField] private float pSpeed = 2f;
    [SerializeField] private float pJumpHigh = 2f;
    [SerializeField] private float pJumpMaxHigh = 0.5f;
    [SerializeField] private float pJumpCD = 0.5f;
    public float PSpeed => pSpeed;
    public float PJumpHigh => pJumpHigh;
    public float PJumpMaxHigh => pJumpMaxHigh;
    public float PJumpCD => pJumpCD;
    public void SetPJumpCD(float newCD)
    {
        pJumpCD = newCD;
    }
    public float GroundHigh{get; private set;} = 0f;
    public void SetGroundHigh(float newHigh)
    {
        GroundHigh = newHigh;
    }
    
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
    public JumpState JumpState { get; private set; }
    #endregion

    // Start is called before the first frame update
    void Awake()
    {
        RB = GetComponent<Rigidbody>(); 
        Fsm = new FSM(); 
        IdleState = new IdleState(this);
        MoveState = new MoveState(this);
        JumpState = new JumpState(this);
    }
    void Start()
    {
        Fsm.ChangeState(IdleState);
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log($"{RB.velocity.x}|{RB.velocity.y}|{RB.velocity.z}");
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
