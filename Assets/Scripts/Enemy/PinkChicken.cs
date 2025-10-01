using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinkChicken : Enemy, IHasStateChange
{

    [SerializeField] Vector3[] heart;
    Vector3 cur;

    protected override void OnEnable()
    {
        base.OnEnable();
        cur = heart[0];
        count = 0;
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
                break; ;
            case IHasStateChange.State.Independent:
                base.Update();
                PuzzleHeart();
                break;
        }
        

    }

    int count;

    void PuzzleHeart()
    {
        transform.position = Vector3.MoveTowards(transform.position, cur, enemyObjectSO.speed * Time.deltaTime);
        if(Vector2.Distance(transform.position, cur) < 0.0001f)
        {
            count++;
            if(count + 1 > heart.Length)
            {
                cur = heart[0];
                count = 0;
                return;
            }
            cur = heart[count];
        }
    }

}
