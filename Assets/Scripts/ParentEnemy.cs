using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParentEnemy : MonoBehaviour
{

    [SerializeField] float moveSpeed = 1.5f;
    [SerializeField]
    Vector3[] posZicZac;
    private void Awake()
    {
    }
    private void OnEnable()
    {
        Enemy.OnChickenDeadClass += Enemy_OnChickenDead;
        curPosZicZac = posZicZac[0];
    }

    Vector3 curPosZicZac;
   

    public enum State
    {
        None,
        Rotate,
        ZicZac,
        Static
    }
    State state = State.None;

    private void Enemy_OnChickenDead(object sender, System.EventArgs e)
    {
        if(transform.childCount <= 0)
        {
            DestroySelf();
        }
    }


    private void Update()
    {
        switch (state)
        {
            case State.None:
                MoveDown();
                break;
            case State.Rotate:
                float rotSpeed = 15f;
                transform.Rotate(Vector3.forward* Time.deltaTime * rotSpeed);
                MoveDown();
                break;
            case State.ZicZac:
                transform.position = Vector3.MoveTowards(transform.position, curPosZicZac, moveSpeed * Time.deltaTime);
                if(Vector3.Distance(transform.position, curPosZicZac) < 0.0001f)
                {
                    int indexOfCurPoint = Array.IndexOf(posZicZac, curPosZicZac);
                    if (indexOfCurPoint + 1 <= posZicZac.Length - 1)
                    {
                        curPosZicZac = posZicZac[indexOfCurPoint + 1];
                    }

                    else
                    {
                        curPosZicZac = posZicZac[0];
                    }
                    
                }
                break;
            case State.Static:
                break;
        }
    }

    void DestroySelf()
    {
        Enemy.OnChickenDeadClass -= Enemy_OnChickenDead;
        for(int i = 0; i< transform.childCount; i++)
        {
            transform.GetChild(i).SetParent(null);
        }
        ObjectPool.Ins.ReleaseGameObject(PrefConst.PARENT_ENEMY, gameObject);
    
    }

    public void SetState(State state)
    {
     this.state = state;   
    }

   void MoveDown()
    {

        transform.position += (Vector3)Vector2.down * moveSpeed * Time.deltaTime;
    }

    private void OnDestroy()
    {
        Enemy.OnChickenDeadClass -= Enemy_OnChickenDead;
    }
}
