using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CountDownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countDownText;
    private void Start()
    {
        KitchenGameManager.Instance.OnCountDown += Instance_OnCountDown;


        Hide();
    }

    private void Instance_OnCountDown(object sender, System.EventArgs e)
    {
        if (KitchenGameManager.Instance.IsCountDown())
        {
            Show();

            countDownText.text = Mathf.Ceil(KitchenGameManager.Instance.GetCountDownTimer()).ToString();
        }
        else
        {
            Hide();
        }
    }



    private void Hide()
    {
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
}
