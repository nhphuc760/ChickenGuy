using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyList_Level", menuName = "ScriptableObjects/EnemyList_LevelSO")]
public class EnemyListLevel : ScriptableObject
{
    public List<EnemyObjectSO> enemyListLevelSO;
}
