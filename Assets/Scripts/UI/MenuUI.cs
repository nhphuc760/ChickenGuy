using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [SerializeField] Button playBTN;
    [SerializeField] Button quitBTN;


    private void Awake()
    {
        playBTN.onClick.AddListener(() => { SceneLoader.LoadeScene(SceneLoader.Scene.GameScene); });
        quitBTN.onClick.AddListener(() => {
            Application.Quit();
        });
    }
}
