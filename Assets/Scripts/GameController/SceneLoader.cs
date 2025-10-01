using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static  class SceneLoader 
{

    public enum Scene
    {
        GameScene,
        MenuScene
    }
    public static void LoadeScene(Scene scene)
    {
        SceneManager.LoadScene(scene.ToString());
    }
}
