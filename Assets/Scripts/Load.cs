using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Load 
{
    public  enum LoadManager
    {
        MainMenu,
        Loading,
        GemeScene
    }

    public static LoadManager loadScene;


    public static void LoadTheLoadingScene(LoadManager loadManager)
    {
        Load.loadScene = loadManager;

        SceneManager.LoadScene(LoadManager.Loading.ToString()); 

    }
    public static void LoadTheScene()
    {
        SceneManager.LoadScene(loadScene.ToString());
    }
}
