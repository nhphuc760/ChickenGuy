using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "GunObjectSO", menuName = "ScriptableObjects/GunObjectSO")]

public class GunSO :ScriptableObject
{
    public List<RecipeBulletSO> gunList;

}
