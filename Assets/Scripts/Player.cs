using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Ins { get; private set; }


    [SerializeField] Rigidbody2D rb;
   
     [SerializeField] float moveSpeed = 5f;
    [SerializeField] GunSO gunListSO;
    
    [SerializeField] int maxHealth;
    int curHealth;
    Vector2 fixZoneX = new Vector2(-2.67f, 2.67f);
    Vector2 fixZoneY = new Vector2(-5.3f, 5.3f);
   

    Gun curGun;
    int curLevel;
               

    public event EventHandler<OnChickenLegPickupEventArgs> OnChickenLegPickup;
    public event EventHandler OnItemPickup;
    public event EventHandler OnUpgradeLevel;
    public event EventHandler OnDie;
    public event EventHandler<OnHealthChangeEventArgs> OnHealthChange;
    public event EventHandler OnSetActiveProtected;
    public class OnHealthChangeEventArgs: EventArgs
    {
        public float fillAmount;
    }

    public class OnChickenLegPickupEventArgs : EventArgs
    {
        public int score;
    }
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this; 
        }
        else
        {
            Destroy(gameObject);
        }
       
    }

    private void Start()
    {
        curHealth = maxHealth;
        curLevel = 1;
        expUpgrade = Mathf.RoundToInt(curLevel + factor);
        Gun get = GetGun(curLevel);
        if(get != null)
        {
           curGun = Instantiate(get, transform);
        }
    }

    private void Update()
    {
        Move();

        

        
    }

    void Move()
    {
        Vector2 dir = GameInput.Ins.GetInputMovementNormalize();
        Vector2 position = transform.position;
        if (dir == Vector2.zero) return;
        if (position.x <= fixZoneX.x && dir.x < 0 || position.y <= fixZoneY.x && dir.y < 0 || position.x >= fixZoneX.y && dir.x > 0 || position.y >= fixZoneY.y && dir.y > 0) return;
        transform.position += (Vector3)dir * Time.deltaTime * moveSpeed;


    }

    

    private void OnTriggerEnter2D(Collider2D col)
    {
        
        if(col.TryGetComponent<Item>(out Item item))
        {
            OnItemPickup?.Invoke(this, EventArgs.Empty);
            AddExp();
            item.DestroySelf();
        }
    }


    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.TryGetComponent<ChikenLeg>(out ChikenLeg leg))
        {
            OnChickenLegPickup?.Invoke(this, new OnChickenLegPickupEventArgs { score = leg.Score});
            leg.DestroySelf();
        }
    }

    public void TakeDamage(int damage)
    {
        curHealth -= damage;
        curHealth = Mathf.Max(0, curHealth);
        if(curHealth == 0)
        {
            Die();
            return;
        }
        OnHealthChange?.Invoke(this, new OnHealthChangeEventArgs { fillAmount = (float)curHealth / maxHealth });
    }

    void Die()
    {
        OnDie?.Invoke(this, EventArgs.Empty);
        GameManager.Ins.TriggerGameOver();
    }

    void UpGradeLevel()
    {
       
        curLevel++;
        expUpgrade = Mathf.RoundToInt(curLevel + factor);
       
        Gun getGun = GetGun(curLevel);
        if(getGun != null)
        {
            Gun _temp = curGun;
            curGun = null;
            _temp.DestroySelf();
          
            curGun= Instantiate(getGun, transform);
            OnUpgradeLevel?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            OnSetActiveProtected?.Invoke(this, EventArgs.Empty);
        }

            curExp = 0;
    }


    [SerializeField] float factor = 3.28f;
    // exp tang theo level duoc bieu dien bang do thi duong thang y = 1.14x + 3(y = x + 3.28);
    int curExp;
    int expUpgrade;
    void AddExp()
    {
        curExp++;
        if(curExp >= expUpgrade)
        {
            UpGradeLevel();
        }
    }
   
    Gun GetGun(int level)
    {
        //getGun
        int index = level - 1;
        if (index > gunListSO.gunList.Count - 1)
            return null;

        return gunListSO.gunList[index].gunPrefab;
    }

}
