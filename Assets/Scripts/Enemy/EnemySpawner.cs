using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] Transform[] spawnPointCube;
    [SerializeField] Transform[] spawnPointTriangle;
    [SerializeField] Transform[] spawnPointZiczac;
    [SerializeField] Transform[] spawnPointHeart;
    [SerializeField]
    EnemyListLevel[] enemyListLevelsSO;
    [SerializeField] Transform centerParent;
    [SerializeField] Boss bossEnemy;
    public static EnemySpawner Ins { get; private set; }

    //enum State { 
    //    WaitingToStart,
    //    Start,
    //    GameOver,

    //}

    //State state;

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
        Enemy.UnSubcribeEvent();
    }

    private void Start()
    {

        //state = State.WaitingToStart;
        Enemy.OnChickenDeadClass += Enemy_OnChickenDead;
        curWave = 1;
        StartCoroutine(Spawn());
    }

    private void Enemy_OnChickenDead(object sender, EventArgs e)
    {
        curEnemyAlive-=1;
        curEnemyAlive = Mathf.Max(0, curEnemyAlive);
      
    }

    //private void Update()
    //{
    //    switch (state)
    //    {
    //        case State.WaitingToStart:
    //            break;
    //        case State.Start:
    //            break;
    //        case State.GameOver:
    //            break;
    //    }
    //}


    Transform SpawnEnemyCube(string typeName)
    {
        Transform parent = ObjectPool.Ins.GetGameObject(PrefConst.PARENT_ENEMY, centerParent.position, Quaternion.identity).transform;
        for (int i = 0; i < spawnPointCube.Length; i++)
        {
           
            SpawnEnemy(typeName, spawnPointCube[i].position, parent);

        }
        return parent;
    }

    Transform SpawnEnemyZicZac(string typeName)
    {
        Transform parent = ObjectPool.Ins.GetGameObject(PrefConst.PARENT_ENEMY, centerParent.position, Quaternion.identity).transform;
        for (int i = 0; i < spawnPointZiczac.Length; i++)
        {

            SpawnEnemy(typeName, spawnPointZiczac[i].position, parent);

        }
        return parent;
    }
    Transform SpawnEnemyCircle(string typeName, float radius = 2.75f)
    {
        Transform parent = ObjectPool.Ins.GetGameObject(PrefConst.PARENT_ENEMY, centerParent.position, Quaternion.identity).transform;
        int number = 15;
        float angleDistance = 360 / number;
        for (int i = 0; i < number; i++)
        {
            
            float angle = i * angleDistance;
            float x = parent.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
            float y = parent.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
            SpawnEnemy(typeName, new Vector3(x, y, 0), parent);
        }
       return parent;
    }
    Transform SpawnEnemyTriangle(string typeName)
    {
        Transform parent = ObjectPool.Ins.GetGameObject(PrefConst.PARENT_ENEMY, centerParent.position, Quaternion.identity).transform;
        for (int i = 0; i < spawnPointTriangle.Length; i++)
        {
            SpawnEnemy(typeName, spawnPointTriangle[i].position, parent);
        }
        return parent;
    }

    Transform SpawnEnemyHeart(string typeName)
    {
        Transform parent = ObjectPool.Ins.GetGameObject(PrefConst.PARENT_ENEMY, centerParent.position, Quaternion.identity).transform;
        for (int i = 0; i < spawnPointHeart.Length; i++)
        {
            
            SpawnEnemy(typeName, spawnPointHeart[i].position, parent);

        }
        return parent;
    }

    void SpawnEnemy(string type, Vector3 position, Transform parent)
    {
        GameObject obj = ObjectPool.Ins.GetGameObject(type, position, Quaternion.identity);
        obj.transform.parent = parent;
    }

   

    [SerializeField] int maxWave;
    int curWave;
    [SerializeField] float factor;
    [SerializeField] float timeWaitingToStart;
    int curEnemyAlive;

    void NextWave()
    {
        curWave++;
        if(curWave >= maxWave)
        {
            //state = State.GameOver;
            Enemy.OnChickenDeadClass -= Enemy_OnChickenDead;
        }
    }
    
    IEnumerator Spawn()
    {
        yield return new WaitForSeconds(timeWaitingToStart);

    
        while (true)
        {
            if(curWave >= maxWave)
            {
                //Spawn Boss
                if(bossEnemy != null)
                {
                    Instantiate(bossEnemy, centerParent.position, Quaternion.identity);
                   
                }
                yield break;
            }

            int round = curWave;
            while (round > 0)
            {
                round--;

                int rand = UnityEngine.Random.Range(0, 5);
                EnemyListLevel curLevel = enemyListLevelsSO[curWave - 1];


                switch (rand)
                {
                    case 0:

                        Transform parentCube = SpawnEnemyCube(curLevel.enemyListLevelSO[UnityEngine.Random.Range(0, curLevel.enemyListLevelSO.Count)]._name);
                        if (parentCube.TryGetComponent<ParentEnemy>(out ParentEnemy parent))
                        {
                            SetRandomStateParentEnemy(parent);
                           
                            curEnemyAlive = parentCube.childCount;
                        }
                        break;
                    case 1:
                        Transform parentCircle = SpawnEnemyCircle(curLevel.enemyListLevelSO[UnityEngine.Random.Range(0, curLevel.enemyListLevelSO.Count)]._name);
                        if (parentCircle.TryGetComponent<ParentEnemy>(out ParentEnemy parent1))
                        {
                            SetRandomStateParentEnemy(parent1);
                            curEnemyAlive = parentCircle.childCount;
                        }
                        break;
                    case 2:
                        Transform parentTriangle = SpawnEnemyTriangle(curLevel.enemyListLevelSO[UnityEngine.Random.Range(0, curLevel.enemyListLevelSO.Count)]._name);
                        if (parentTriangle.TryGetComponent<ParentEnemy>(out ParentEnemy parent2))
                        {
                            SetRandomStateParentEnemy(parent2);
                            curEnemyAlive = parentTriangle.childCount;
                        }
                        break;
                    case 3:
                        Transform parentHeart = SpawnEnemyHeart(curLevel.enemyListLevelSO[UnityEngine.Random.Range(0, curLevel.enemyListLevelSO.Count)]._name);
                        if (parentHeart.TryGetComponent<ParentEnemy>(out ParentEnemy parent3))
                        {
                            parent3.SetState(ParentEnemy.State.ZicZac);
                            curEnemyAlive = parentHeart.childCount;
                        }
                        break;
                    case 4:
                        Transform parentZiczac = SpawnEnemyZicZac(curLevel.enemyListLevelSO[UnityEngine.Random.Range(0, curLevel.enemyListLevelSO.Count)]._name);
                        if (parentZiczac.TryGetComponent<ParentEnemy>(out ParentEnemy parent4))
                        {
                            parent4.SetState(ParentEnemy.State.ZicZac);
                            curEnemyAlive = parentZiczac.childCount;
                        }
                        break;


                }
                while(curEnemyAlive > 0)
                {
                    yield return null;
                }
                if(round == 0)
                {
                    NextWave();
                }
                
            }

        }
    }

    void SetRandomStateParentEnemy(ParentEnemy parentEnemy)
    {
        int randState = UnityEngine.Random.Range(0, 3);
        if (randState == 0)
            parentEnemy.SetState(ParentEnemy.State.None);
        else if (randState == 1)
        {
            parentEnemy.SetState(ParentEnemy.State.Rotate);
        }
        else if(randState == 2)
        {
            parentEnemy.SetState(ParentEnemy.State.ZicZac);
        }
    }


}
