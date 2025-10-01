using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{



    // Update is called once per frame
    float fixPosY;
    private void Awake()
    {
        fixPosY = Camera.main.orthographicSize;
    }
    void Update()
    {
        float speed = 1.5f;
        transform.Translate(Vector3.down * speed* Time.deltaTime);
        if(transform.position.y <= -fixPosY)
        {
            DestroySelf();
        }
    }


    public void DestroySelf()
    {
        ObjectPool.Ins.ReleaseGameObject(PrefConst.ITEM, gameObject);
    }
}
