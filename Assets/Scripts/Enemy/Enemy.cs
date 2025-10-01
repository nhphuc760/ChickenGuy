using System;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    
    [SerializeField] protected EnemyObjectSO enemyObjectSO;
    [Range(0f, 1f)]
    [SerializeField] protected float ratioChickenLeg;
    [Range(0f, 1f)]
    [SerializeField] protected float ratioItem;
    [Range(0f, 1f)]
    [SerializeField] protected float ratioLayEggs;
    [SerializeField] float timeLayEggsFixed;
    public static event EventHandler OnChickenDeadClass;
    public static event EventHandler OnChickenHurt;
    public event EventHandler OnDie;
    protected int curHealth;
    float time;
    bool isActive;
    float timeLayEggs;

    protected virtual void OnEnable()
    {
        curHealth = enemyObjectSO.maxHealth;
        isActive = true;
        timeLayEggs = RandomTimeLayEgg();
        
    }

    protected virtual void Start()
    {
        
    }

    protected virtual void Update()
    {
        LayEggs();
        transform.forward = Vector3.forward;
    }

    public virtual void TakeDamage(int dame)
    {
        curHealth -= dame;
        curHealth = Mathf.Max(0, curHealth);
        if (curHealth <= 0)
        {
            Die();
            
            return;
        }
        OnChickenHurt.Invoke(this, EventArgs.Empty);
    }
    public virtual void Die()
    {
        if (!isActive) return;
        isActive = false;
        OnChickenDeadClass?.Invoke(this, EventArgs.Empty);
        OnDie?.Invoke(this, EventArgs.Empty);
        float rand = UnityEngine.Random.Range(0f, 1f);
        if (rand <= ratioChickenLeg)
        {
            ObjectPool.Ins.GetGameObject(PrefConst.CHICKEN_LEG, transform.position, Quaternion.identity);
        }
        else if (rand > ratioChickenLeg && rand <= ratioItem + ratioChickenLeg)
        {
            ObjectPool.Ins.GetGameObject(PrefConst.ITEM, transform.position, Quaternion.identity);
        }
        

      
    }

    protected virtual void LayEggs()
    {
        time += Time.deltaTime;
        if (time >= timeLayEggs)
        {
            float rand = UnityEngine.Random.Range(0f, 1f);
            if (rand <= ratioLayEggs)
            {
                SpawnEgg(transform.position, Quaternion.identity);
                timeLayEggs = RandomTimeLayEgg();
            }
            time = 0;
        }
    }

    protected virtual GameObject SpawnEgg(Vector3 pos, Quaternion quaternion)
    {
      return  ObjectPool.Ins.GetGameObject(PrefConst.EGG, pos, quaternion);
    }
    
    
    public static void UnSubcribeEvent()
    {
        OnChickenDeadClass = null;
    }

    public void DestroySelf()
    {
        ObjectPool.Ins.ReleaseGameObject(enemyObjectSO._name, gameObject);
    }


    float RandomTimeLayEgg()
    {
        float offset = 0.3f;
        return UnityEngine.Random.Range(timeLayEggsFixed- offset, timeLayEggsFixed + offset);
    }

    protected virtual void MoveDown()
    {
        transform.position += Vector3.down * enemyObjectSO.speed * Time.deltaTime;
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<Player>(out Player player))
        {
            player.TakeDamage(enemyObjectSO.dame);
        }
    }
}
