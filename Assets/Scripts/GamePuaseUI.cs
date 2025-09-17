using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePuaseUI : MonoBehaviour
{
    public static GamePuaseUI Instance { get; private set; }
    [SerializeField] private Button resume;
    [SerializeField] private Button option;
    [SerializeField] private Button quit;

    private void Awake()
    {
        Instance = this;

        resume.onClick.AddListener(() =>
        {
            KitchenGameManager.Instance.PauseTheGame();
        });
        quit.onClick.AddListener(() =>
        {
            Load.LoadTheLoadingScene(Load.LoadManager.MainMenu);    
        });
        option.onClick.AddListener(() =>
        {
            OptionUI.Instance.Show();
        });
    }
    private void Start()
    {
        Hide();
    }

    public void Hide()
    {
        transform.gameObject.SetActive(false);
    }
    public void Show()
    {
        transform.gameObject.SetActive(true);
    }
}
