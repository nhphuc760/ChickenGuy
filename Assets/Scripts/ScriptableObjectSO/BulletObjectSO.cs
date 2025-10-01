using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletObjectSO", menuName = "ScriptableObjects/BulletSO")]

public class BulletObjectSO : ScriptableObject
{
    public string id;
    public int damage;
    public float speed;
}
