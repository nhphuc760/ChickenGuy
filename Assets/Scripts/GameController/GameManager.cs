using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Ins { get; private set; }
    
    int _score;

    public event EventHandler OnGamePaused;
    public event EventHandler OnGameUnPaused;
    public event EventHandler OnGameOver;
    public event EventHandler<OnAddScoreEventArgs> OnAddScore;
    public event EventHandler OnGameWin;

    public class OnAddScoreEventArgs : EventArgs
    {
        public int score;
    }
    
    private void Awake()
    {
        if(Ins == null)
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
        GameInput.Ins.OnGamePause += GameInput_OnGamePause;
        Player.Ins.OnChickenLegPickup += Player_OnChickenLegPickup;
    }

    private void Player_OnChickenLegPickup(object sender, Player.OnChickenLegPickupEventArgs e)
    {
        AddScore(e.score);
    }

    private void GameInput_OnGamePause(object sender, EventArgs e)
    {
        PauseGame();
    }

    public void AddScore(int score)
    {

        _score += score;
        OnAddScore?.Invoke(this, new OnAddScoreEventArgs { score = _score});
    }


    public void PauseGame()
    {
        OnGamePaused?.Invoke(this, EventArgs.Empty);
        Time.timeScale = 0f;
    }

     public void UnpauseGame()
    {
        OnGameUnPaused?.Invoke(this, EventArgs.Empty);
        Time.timeScale = 1f;
    }
    

    public void TriggerGameOver()
    {

        OnGameOver?.Invoke(this, EventArgs.Empty);
    }
    public void TriggerGameWin()
    {
        OnGameWin?.Invoke(this, EventArgs.Empty);
    }

}
