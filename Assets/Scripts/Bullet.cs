using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] BulletObjectSO bulletObjectSO;

    private void OnEnable()
    {
        StartCoroutine(ReleaseObject());
    }


    private void Update()
    {
        
        // transform.position += Vector3.up * Time.deltaTime * speed;
        transform.Translate(bulletObjectSO.speed * transform.up * Time.deltaTime);
    }
    IEnumerator ReleaseObject()
    {
        float timeRelease = 2f;
        yield return new WaitForSeconds(timeRelease);
        DestroySelf();
    }

     public void DestroySelf()
    {
        ObjectPool.Ins.ReleaseGameObject(bulletObjectSO.id, gameObject);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.TryGetComponent<Enemy>(out Enemy enemy) )
        {
         
            enemy.TakeDamage(bulletObjectSO.damage);
            DestroySelf();
        }
    }

}
