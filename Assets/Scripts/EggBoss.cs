using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggBoss :Egg
{

    protected override void OnEnable()
    {
        base.OnEnable();
        SetInitVelocity();
    }

    public void SetInitVelocity()
    {
        float speed = 5f;
        _rb.velocity = -transform.up * speed;
    }
}
