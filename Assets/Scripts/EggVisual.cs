using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EggVisual : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Egg behaviour;
    private void Awake()
    {
        if(behaviour != null)
        {
            behaviour.OnBreak += Behaviour_OnBreak;
        }
    }

    private void Behaviour_OnBreak(object sender, System.EventArgs e)
    {
        if (animator)
        {
            animator.SetTrigger(PrefConst.AnimatorParameter.EggBreak.ToString());
            //StartCoroutine(DestroyCoolDown());
        }
    }
    public void ReleaseEventAniamation()
    {
        behaviour.DestroySelf();
    }
}
