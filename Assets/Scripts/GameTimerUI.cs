using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameTimerUI : MonoBehaviour
{
    [SerializeField] private Image timerIndicator;
    private void Start()
    {
        KitchenGameManager.Instance.OnCountDown += Instance_OnCountDown;
    }

    private void Instance_OnCountDown(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameStarts())
        {
            Show();
            timerIndicator.fillAmount = KitchenGameManager.Instance.GetGameTimer();
        }
        else
        {
            Hide();
        }
    }
    private void Hide()
    {
        transform.gameObject.SetActive(false);
    }
    private void Show()
    {
        transform.gameObject.SetActive(true);
    }
}
