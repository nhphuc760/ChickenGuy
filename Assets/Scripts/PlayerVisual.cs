using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] Image hpFillAmount;
    Player player;
    private void Awake()
    {
        player = GetComponent<Player>();
    }
    private void Start()
    {
        if(player != null)
        {
            player.OnHealthChange += Player_OnHealthChange;
        }
    }

    private void Player_OnHealthChange(object sender, Player.OnHealthChangeEventArgs e)
    {
        if (hpFillAmount == null) return;
        hpFillAmount.fillAmount = e.fillAmount;
    }
}
