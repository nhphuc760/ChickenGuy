using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IHasStateChange 
{
    public enum State
    {
        Independent,
        Depend
    }

 
    public void SetState(State state);
    public void SetParent(Transform parent);    
}
