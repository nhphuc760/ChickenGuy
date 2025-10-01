using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunStraight : Gun
{
    [SerializeField] Transform[] firePoint;

    public override void Shoot()
    {
        for(int i = 0; i< recipeBulletSO.bulletRecipe.Count; i++)
        {
            SpawnBullet(recipeBulletSO.bulletRecipe[i].id, Vector2.up, firePoint[i].position);
        }
        
    }
}
