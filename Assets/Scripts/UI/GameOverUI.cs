using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] Button replayBTN;
    [SerializeField] Button mainMenuBTN;
    private void Awake()
    {
        replayBTN.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SceneLoader.LoadeScene(SceneLoader.Scene.GameScene);
        });
        mainMenuBTN.onClick.AddListener(() => {
            Time.timeScale = 1f;
            SceneLoader.LoadeScene(SceneLoader.Scene.MenuScene);
        } );
        
        
    }
    

    private void GameManager_OnGameOver(object sender, System.EventArgs e)
    {
        Time.timeScale = 0f;
        Show();
    }

    private void Start()
    {
        GameManager.Ins.OnGameOver += GameManager_OnGameOver;
        Hide();
    }
    void Show()
    {
        gameObject.SetActive(true);
    }
    void Hide()
    {
        gameObject.SetActive(false);
    }
}
