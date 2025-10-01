using UnityEngine;
using UnityEngine.UI;

public class BossVisual : MonoBehaviour
{
    Boss boss;
    [SerializeField] Image healthBar;
    private void Awake()
    {
        boss = GetComponent<Boss>();
    }
    private void Start()
    {
        boss.OnHealthChange += Boss_OnHealthChange;
    }

    private void Boss_OnHealthChange(object sender, Boss.OnHealthChangeEventArgs e)
    {
        if (healthBar == null)
            return;
        Color color = Color.Lerp(Color.red, Color.green, e.fillAmount);
        healthBar.color = color;
        healthBar.fillAmount = e.fillAmount;
    }
}
