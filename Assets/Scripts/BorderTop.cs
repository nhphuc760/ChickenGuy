using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BorderTop : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<Bullet>(out Bullet bullet))
        {
            bullet.DestroySelf();
        }
        if(collision.TryGetComponent<Egg>(out Egg egg))
        {
            egg.DestroySelf();
        }

    }


}
