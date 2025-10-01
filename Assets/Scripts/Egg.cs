using System;
using System.Collections;
using UnityEngine;

public class Egg : MonoBehaviour
{
    public static EventHandler OnEggBreakClass;
    public event EventHandler OnBreak;
    [SerializeField] protected Rigidbody2D _rb;
    [SerializeField] protected int dame = 5;
    protected bool isBreak;
    protected virtual void OnEnable()
    {
        SetVariableOnEnable();
        StartCoroutine(DestroyCoolDown());
    }


    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent<Player>(out Player player))
        {

            Break();
            
            player.TakeDamage(dame);

        }
        if(collision.gameObject.TryGetComponent<Ground>(out Ground ground))
        {
            _rb.bodyType = RigidbodyType2D.Static;
            Break();

        }
        
        if(collision.gameObject.TryGetComponent<BorderSide>(out BorderSide boderSide))
        {
            Break();
        }
        
    }

  

    protected virtual void SetVariableOnEnable()
    {
        isBreak = false;
        _rb.bodyType = RigidbodyType2D.Dynamic;
    }


    IEnumerator DestroyCoolDown()
    {
        float timeDestroy = 5f;
        yield return new WaitForSeconds(timeDestroy);
        DestroySelf();
    }

    public void DestroySelf()
    {
       
        
        ObjectPool.Ins.ReleaseGameObject(PrefConst.EGG, gameObject);
    }

    public virtual void Break()
    {
        if (isBreak) return;
        isBreak = true;
        OnBreak?.Invoke(this, EventArgs.Empty);
        OnEggBreakClass?.Invoke(this, EventArgs.Empty);
    }


   
}
