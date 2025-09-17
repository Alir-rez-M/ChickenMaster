using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectecCounter : MonoBehaviour
{
    [SerializeField] BaseCounter baseCounter;
    [SerializeField] GameObject[] selectVisual;
    private void Start()
    {
        Player.Instance.OnSelectedCounter += Player_OnSelectedCounter;
    }

    private void Player_OnSelectedCounter(object sender, Player.OnSelectedCounterEventArgs e)
    {
        if (e.baseCounter == baseCounter)
        {
            Show();
        }
        else
        {
            Hide();
        }
    }
    private void Hide()
    {
        foreach (GameObject selectedVisual in selectVisual)
        {
            selectedVisual.SetActive(false);
        }
    }
    private void Show()

    {
        foreach (GameObject selectedVisual in selectVisual)
        {
            selectedVisual.SetActive(true);
        }
    }
}
