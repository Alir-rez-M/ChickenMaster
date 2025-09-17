using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingScene : MonoBehaviour
{
    bool IsSceneLoaded = true;
    

    // Update is called once per frame
    void Update()
    {
        if (IsSceneLoaded)
        {
            IsSceneLoaded = false;

            Load.LoadTheScene();
        }
        Time.timeScale = 1.0f;
    }
}
