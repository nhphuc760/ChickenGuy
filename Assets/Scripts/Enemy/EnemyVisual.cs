using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Enemy behaviour;

    private void Awake()
    {
        if (behaviour != null)
        {
            behaviour.OnDie += Behaviour_OnDie;
        }
        
    }


    private void Behaviour_OnDie(object sender, System.EventArgs e)
    {
        if(animator != null)
        animator.SetTrigger(PrefConst.AnimatorParameter.Die.ToString());
    }

    public void Release()
    {
        behaviour.DestroySelf();
    }


}
