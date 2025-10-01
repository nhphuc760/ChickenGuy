using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;




public class ObjectPool : MonoBehaviour
{
    [Serializable]
    public class PoolObject
    {
        public string name;
        public GameObject prefab;
        public int initialSize;
        public int maxSize;
    }
    public static ObjectPool Ins { get; private set; }
    [SerializeField] List<PoolObject> listObjectPool;
    Dictionary<string, ObjectPool<GameObject>> pools = new Dictionary<string, ObjectPool<GameObject>>();
    private void Awake()
    {

        if(Ins == null)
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
        
        foreach (PoolObject pool in listObjectPool)
        {
            ObjectPool<GameObject> objectPool = null;
            objectPool = new ObjectPool<GameObject>(
                createFunc: () => Instantiate(pool.prefab),
                actionOnGet: obj => {
                    if (obj.IsDestroyed())
                    {
                        return;
                    }
                    obj.SetActive(true);

                },
                actionOnRelease: obj => obj.SetActive(false),
                actionOnDestroy: obj => {
                    if (Application.isPlaying)
                    {
                        Destroy(obj);
                    }
                    else
                    {
                        DestroyImmediate(obj, false);
                    }
                },
                false,
                pool.initialSize,
                pool.maxSize

            );
            pools.Add(pool.name, objectPool);
        }
    }

    public GameObject GetGameObject(string name, Vector3 pos, Quaternion quaternion)
    {
        if (!pools.ContainsKey(name))
        {
            Debug.Log($"{name} is not exists in Pool");
            return null;
        }
        GameObject obj = pools[name].Get();
        if(obj == null)
            return null;
        obj.transform.position = pos;
        obj.transform.rotation = quaternion;
        return obj;
    }

    public void ReleaseGameObject(string name, GameObject obj)
    {
        if (!pools.ContainsKey(name))
        {
            Debug.Log($"{name} is not exists in Pool");
            return;
        }
        if(obj.transform.parent != null) 
            obj.transform.SetParent(null);
        pools[name].Release(obj);
    }
}
