using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunCurve : Gun
{

    [SerializeField] float angleShoot;
    [SerializeField] Transform firePoint;
    
    public override void Shoot()
    {

        int numberBullet = recipeBulletSO.bulletRecipe.Count;
        if(numberBullet < 3)
        {
            Debug.Log("GunCurve: So dan ban ra it nhat la 3");
            return;
        }
        float angleDis = angleShoot / (recipeBulletSO.bulletRecipe.Count - 1);
        for (int i = 0; i < recipeBulletSO.bulletRecipe.Count; i++)
        {
            float angle = (i * angleDis) + (180 - angleShoot) / 2;
            Vector2 point = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            SpawnBullet(recipeBulletSO.bulletRecipe[i].id, point, firePoint.position);
        }
    }


    private void OnDrawGizmos()
    {

        if(recipeBulletSO == null || firePoint == null)
        {
            return;
        }
        Gizmos.color = Color.green;
        float angleDis = angleShoot/(recipeBulletSO.bulletRecipe.Count - 1);
       
       for(int i = 0; i< recipeBulletSO.bulletRecipe.Count; i++)
        {
            float angle = (i * angleDis) + (180 - angleShoot) / 2;
            Vector2 point = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            Gizmos.DrawLine(firePoint.position, point * 5f);
        }
    }

}
