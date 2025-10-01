using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BulletRecipe", menuName = "ScriptableObjects/BulletRecipeSO")]
public class RecipeBulletSO : ScriptableObject
{
    public Gun gunPrefab;
    public List<BulletObjectSO> bulletRecipe;
}
