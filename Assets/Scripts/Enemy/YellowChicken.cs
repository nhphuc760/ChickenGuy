using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowChicken : Enemy, IHasStateChange
{

    Transform player;

    protected override void Start()
    {
        base.Start();
        player = Player.Ins.transform;
        
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        SetState(IHasStateChange.State.Depend);
    }
    public void SetParent(Transform parent)
    {
       transform.parent = parent;
    }



    IHasStateChange.State state;

    public void SetState(IHasStateChange.State state)
    {
      this.state = state;
    }

    protected override void Update()
    {
        switch (state) {
            case IHasStateChange.State.Depend:
                base.Update();
                break;
            case IHasStateChange.State.Independent:
                base.Update();
                MoveToPlayer();
                break;
        }

        
       
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.position, enemyObjectSO.speed * Time.deltaTime);
    }
   
}
