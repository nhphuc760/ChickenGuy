using System;
using UnityEngine;

[Serializable]
public class Gun : MonoBehaviour
{
    [SerializeField] protected int bulletPerSecond;//speed
    [SerializeField] protected RecipeBulletSO recipeBulletSO;

    float time;
    public static event EventHandler OnGunFire;
    protected virtual  void Update()
    {
        time += Time.deltaTime;
        if (time >= 1 / (float)bulletPerSecond)//ban lien tuc
        {
            Shoot();
            time = 0;
        }
    }

    public virtual void Shoot()
    {
        SpawnBullet(recipeBulletSO.bulletRecipe[0].id, Vector2.up, transform.position);
        OnGunFire?.Invoke(this, EventArgs.Empty);
    }
    protected virtual void SpawnBullet(string bulletType, Vector2 direction, Vector2 position)
    {
        
        GameObject bullet = ObjectPool.Ins.GetGameObject(bulletType, position, Quaternion.identity);
        if (bullet == null) return;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.eulerAngles = new Vector3(0, 0, angle - 90f);
        //bullet.transform.up = direction;
    }

    public virtual void DestroySelf()
    {
        Destroy(gameObject);
    }


}
