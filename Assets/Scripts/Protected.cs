using System.Collections;
using UnityEngine;

public class Protected : MonoBehaviour
{
    [SerializeField] float lifeTime = 10f;
    private void Start()
    {
        Player.Ins.OnSetActiveProtected += Player_OnSetActiveProtected;
        Hide();
    }

    private void OnEnable()
    {
        StartCoroutine(LifeTime());
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<Enemy>(out Enemy enemy))
        {
            if(enemy is not Boss)
            {
                enemy.Die();
            }
        }
        if(collision.TryGetComponent<Egg>(out Egg egg))
        {
            egg.Break();
        }
    }

    private void Player_OnSetActiveProtected(object sender, System.EventArgs e)
    {
        Show();
    }

    void Show()
    {
        gameObject.SetActive(true);
    }
    void Hide()
    {
        gameObject.SetActive(false);
    }

    IEnumerator LifeTime()
    {
        yield return new WaitForSeconds(lifeTime);
        Hide();
    }
}
