using UnityEngine;
using UnityEngine.UI;

public class GameWinUI : MonoBehaviour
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
    



    private void Start()
    {
        GameManager.Ins.OnGameWin += GameManager_OnGameOver; 
        Hide();
    }

    private void GameManager_OnGameOver(object sender, System.EventArgs e)
    {
        Show();
        Time.timeScale = 0f;
       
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
