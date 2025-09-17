using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI deliverdOrdersText;
    private void Start()
    {
        KitchenGameManager.Instance.OnCountDown += Instance_OnCountDown;

        Hide();
    }

    private void Instance_OnCountDown(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsGameOver())
        {
            Show();
            deliverdOrdersText.text = DeliveryManager.instance.deliveredorders.ToString();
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
