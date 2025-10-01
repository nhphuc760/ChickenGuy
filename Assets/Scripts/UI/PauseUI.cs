using UnityEngine;
using UnityEngine.UI;
using System;

public class PauseUI : MonoBehaviour
{
    [SerializeField] Button resumeBTN;
    [SerializeField] Button mainMenuBTN;

    private void Awake()
    {
        resumeBTN.onClick.AddListener(() => {
            GameManager.Ins.UnpauseGame();
        });
        mainMenuBTN.onClick.AddListener(() => {
            SceneLoader.LoadeScene(SceneLoader.Scene.MenuScene);
        });
        
    }


    private void Start()
    {
        GameManager.Ins.OnGamePaused += GameManager_OnGamePaused;
        GameManager.Ins.OnGameUnPaused += GameManager_OnGameUnPaused;
        Hide();
    }

    private void GameManager_OnGameUnPaused(object sender, EventArgs e)
    {
        Hide();
    }

    private void GameManager_OnGamePaused(object sender, EventArgs e)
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
}
