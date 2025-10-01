using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "EnemyOjbectSO", menuName = "ScriptableObjects/EnemySO")]
public class EnemyObjectSO : ScriptableObject
{
    public string _name;
    public GameObject prefab;
    public int maxHealth; //mau
    public int dame; // sat thuong
    public float speed;
}
