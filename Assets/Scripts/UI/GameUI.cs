using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;


    private void Start()
    {
        GameManager.Ins.OnAddScore += GameManager_OnAddScore;
        if (scoreText != null )
        scoreText.text = 0.ToString();
    }

    private void GameManager_OnAddScore(object sender, GameManager.OnAddScoreEventArgs e)
    {
        if(scoreText != null)
        {
            scoreText.text = e.score.ToString();
        }
    }

}
