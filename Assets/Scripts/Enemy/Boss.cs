using System;
using UnityEngine;

public class Boss : Enemy, IHasStateChange
{
    IHasStateChange.State state;
    Transform player;
    [SerializeField] Vector3[] pointZiczac;
    Vector3 curPointZiczac;
    int indexOfCurPointZicZac;

    int timeChangState;
    float timeCountChangeState;
    public event EventHandler<OnHealthChangeEventArgs> OnHealthChange;
    public class OnHealthChangeEventArgs : EventArgs
    {
        public float fillAmount;
    }
    protected override void Start()
    {
        curPointZiczac = pointZiczac[0];
        stateMachine = StateMachine.MoveSideLayEgg;
        timeChangState = RandomTimeChangeState();
        indexOfCurPointZicZac = 0;
        state = IHasStateChange.State.Depend;
        player = Player.Ins.transform;
    }
    protected override void Update()
    {
        switch (state) {
            case IHasStateChange.State.Depend:
                MoveDown();
                break;
            case IHasStateChange.State.Independent:
                IndependenceBehaviour();
                timeCountChangeState += Time.deltaTime;
                if(timeCountChangeState >=  timeChangState)
                {
                    stateMachine = RandomState();
                    timeCountChangeState = 0;
                    timeChangState = RandomTimeChangeState();
                    transform.eulerAngles = Vector3.zero;
                }
                break;
        }


    }

    public override void Die()
    {
        Destroy(gameObject);
        GameManager.Ins.TriggerGameWin();
    }

   
    public void SetParent(Transform parent)
    {
        transform.parent = parent;
    }

    public void SetState(IHasStateChange.State state)
    {
        this.state = state;
    }

    enum StateMachine
    {
        MoveSideLayEgg,
        LayEggOnSite,
        LayEggFan,
        MoveZicZac
        


    }
    StateMachine stateMachine;
    void IndependenceBehaviour()
    {
        switch (stateMachine) {
            case StateMachine.MoveSideLayEgg:
                float sideSpeed = 5f;
                float posX = Mathf.Lerp(transform.position.x, player.position.x, sideSpeed * Time.deltaTime);
                transform.position = new Vector3 (posX, transform.position.y, 0);
                LayEggs();
                break;
            case StateMachine.LayEggOnSite:
                Vector3 dir = transform.position - player.position;
                float speedRot = 5f;
                transform.up = Vector3.Slerp(transform.up, dir, speedRot * Time.deltaTime);
                int eggPerSecond = 3;
                timeLayEggOnSite += Time.deltaTime;
                if(timeLayEggOnSite >= 1 / (float)eggPerSecond)
                {
                    
                   EggBoss eggBoss = SpawnEgg( transform.position, transform.rotation).GetComponent<EggBoss>();
                    eggBoss.SetInitVelocity();
                    timeLayEggOnSite = 0;   
                }
                break;
            case StateMachine.LayEggFan:
                timeLayEggFan += Time.deltaTime;
                float timeSpawn = 1f;
                if(timeLayEggFan >= timeSpawn)
                {
                    LayEggsFan(UnityEngine.Random.Range(3, 6));
                    timeLayEggFan = 0;
                }
                break;
            case StateMachine.MoveZicZac:
               transform.position = Vector3.MoveTowards(transform.position, curPointZiczac, enemyObjectSO.speed * Time.deltaTime);
                if(Vector2.Distance(transform.position, curPointZiczac) < 0.0001f)
                {
                    indexOfCurPointZicZac++;
                    if(indexOfCurPointZicZac + 1> pointZiczac.Length)
                    {
                        curPointZiczac = pointZiczac[0];
                        indexOfCurPointZicZac = 0;
                        return;

                    }
                    curPointZiczac = pointZiczac[indexOfCurPointZicZac];
                }
                break;
        }
        
    }
    float timeLayEggOnSite;
    float timeLayEggFan;
    protected override GameObject SpawnEgg(Vector3 pos, Quaternion quaternion)
    {
        return ObjectPool.Ins.GetGameObject(PrefConst.EGG_BOSS, pos, quaternion);
    }

    void LayEggsFan(int number)
    {
        float anglePerEgg = 120f/(number-1);
        for (int i = 0; i < number; i++)
        {
            float angle = (i * anglePerEgg) + 210f;
            //Vector2 dir = new Vector2(Mathf.Cos(Mathf.Deg2Rad * angle), Mathf.Sin(Mathf.Deg2Rad * angle)).normalized;

           EggBoss eggBoss = SpawnEgg(transform.position, Quaternion.Euler(0f, 0f, angle + 90f)).GetComponent<EggBoss>();
            eggBoss.SetInitVelocity();
        }
    }


    StateMachine RandomState()
    {
        int rand = UnityEngine.Random.Range(0, 5);
        switch (rand)
        {
            default:
            case 0:
                return StateMachine.MoveSideLayEgg;
            case 1:
                return StateMachine.LayEggOnSite;
            case 2:
                return StateMachine.LayEggFan;
            case 3:
                return StateMachine.MoveZicZac;
        }
        
    }
    public override void TakeDamage(int dame)
    {
        base.TakeDamage(dame);
        OnHealthChange?.Invoke(this, new OnHealthChangeEventArgs { fillAmount = (float)curHealth/enemyObjectSO.maxHealth});
    }

    int RandomTimeChangeState()
    {
        return UnityEngine.Random.Range(4, 7);
    }

    

}
