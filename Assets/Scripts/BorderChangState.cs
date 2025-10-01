using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BorderChangState : MonoBehaviour
{

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IHasStateChange>(out IHasStateChange enemy))
        {
            enemy.SetState(IHasStateChange.State.Independent);
            enemy.SetParent(null);

        }
    }
}
