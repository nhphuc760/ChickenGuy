using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GreenChicken : Enemy, IHasStateChange
{
    public void SetParent(Transform parent)
    {
        transform.parent = parent;
    }

    IHasStateChange.State state;
    public void SetState(IHasStateChange.State state)
    {
      this.state = state;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        SetState(IHasStateChange.State.Depend);
    }

    protected override void Update()
    {
        switch (state) {
            case IHasStateChange.State.Depend:
                base.Update();
                break;
            case IHasStateChange.State.Independent:
                base.Update();
                MoveDown();
                break;
        }

    }

}
