using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button play;
    [SerializeField] private Button quit;



    private void Awake()
    {
        play.onClick.AddListener(() =>
        {
            Load.LoadTheLoadingScene(Load.LoadManager.GemeScene);
        });
        quit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
