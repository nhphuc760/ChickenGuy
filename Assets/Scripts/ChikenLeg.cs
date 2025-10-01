using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChikenLeg : MonoBehaviour
{
    [SerializeField] float time;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] float foreSpawn;
    [SerializeField] int score;

    public int Score { get => score; private set => score = value; }

    private void OnEnable()
    {
        StartCoroutine(LifeTime());
        //Them fore spawn ngau nhien
        //_rb.AddForce(new vector2(),  ForceMode2D.Impulse);
        //them luc lam quay ngau nhien.
        //_rb.AddTorque();
        RandomForce();
        RandomTorque();
    }


    public void DestroySelf()
    {
        ObjectPool.Ins.ReleaseGameObject(PrefConst.CHICKEN_LEG, gameObject);
    }

    IEnumerator LifeTime()
    {
        yield return new WaitForSeconds(time);
        DestroySelf();
    }

    void RandomForce()
    {
        float minAngle = 0.3f;
        float maxAngle = 1.5f;
        float angle = Random.Range(minAngle, maxAngle);
        float angleNormalize = angle * 100;
        Vector2 dir = new Vector2(Mathf.Cos(angleNormalize  * Mathf.Deg2Rad ), Mathf.Sin(angleNormalize * Mathf.Deg2Rad)).normalized;
        _rb.AddForce(dir * foreSpawn, ForceMode2D.Impulse);
    }

    void RandomTorque()
    {
        int randDir = Random.Range(0f, 1f) <= 0.5f ? 1 : -1;
        _rb.AddTorque(randDir * foreSpawn);
    }

}
