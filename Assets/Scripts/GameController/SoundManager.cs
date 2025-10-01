using UnityEngine;

public class SoundManager : MonoBehaviour
{

    public static SoundManager Ins { get; private set; }
   
    [SerializeField] AudioClip fire;
    [SerializeField] AudioClip gunLevelUp;
    [SerializeField] AudioClip chickenLayEgg;
    [SerializeField] AudioClip[] eggBreak;
    [SerializeField] AudioClip[] chickenHurt;
    [SerializeField] AudioClip[] chickenDeath;
    [SerializeField] AudioClip gameOver;
    [SerializeField] AudioClip gameWin;
    [SerializeField] AudioClip playerDead;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource audioMusic;
    private void Awake()
    {
        if (Ins == null)
        {
            Ins = this;

        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Player.Ins.OnUpgradeLevel += Player_OnUpgradeLevel;
        Egg.OnEggBreakClass += Egg_OnBreak;
        Gun.OnGunFire += Gun_OnGunFire;
        Enemy.OnChickenDeadClass += Enemy_OnChickenDeadClass;
        Enemy.OnChickenHurt += Enemy_OnChickenHurt;
        Player.Ins.OnDie += Player_OnDie;
        GameManager.Ins.OnGameOver += GameManager_OnGameOver;
        GameManager.Ins.OnGameWin += GameManager_OnGameWin;
    }

    private void GameManager_OnGameWin(object sender, System.EventArgs e)
    {
        audioMusic?.Stop();
        AudioSource.PlayClipAtPoint(gameWin, Camera.main.transform.position);
    }

    private void GameManager_OnGameOver(object sender, System.EventArgs e)
    {
        audioMusic?.Stop();
        AudioSource.PlayClipAtPoint(gameOver, Camera.main.transform.position);
    }

    private void Player_OnDie(object sender, System.EventArgs e)
    {
        PlaySound(playerDead, audioSource);
    }

    private void Enemy_OnChickenHurt(object sender, System.EventArgs e)
    {
        PlaySound(chickenHurt, audioSource);
    }

    private void Enemy_OnChickenDeadClass(object sender, System.EventArgs e)
    {
        PlaySound(chickenDeath, audioSource);
    }

    private void Gun_OnGunFire(object sender, System.EventArgs e)
    {
        PlaySound(fire, audioSource);
    }

    private void Egg_OnBreak(object sender, System.EventArgs e)
    {
        PlaySound(eggBreak, audioSource);
    }

    private void Player_OnUpgradeLevel(object sender, System.EventArgs e)
    {
        PlaySound(gunLevelUp, audioSource);

    }

    public void PlaySound(AudioClip clip, AudioSource audioSound)
    {
        audioSound ??= audioSource;
        audioSource.PlayOneShot(clip);
    }
    public void PlaySound(AudioClip[] clips, AudioSource audioSound)
    {
        audioSound??= audioSource;
       
        audioSound.PlayOneShot(clips[Random.Range(0, clips.Length)]);
    }

    private void OnDestroy()
    {
        Egg.OnEggBreakClass -= Egg_OnBreak;
        Gun.OnGunFire -= Gun_OnGunFire;
        Enemy.OnChickenDeadClass -= Enemy_OnChickenDeadClass;
        Enemy.OnChickenHurt -= Enemy_OnChickenHurt;
    }

}
