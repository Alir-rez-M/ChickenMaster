using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookingVisual : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private GameObject[] cookingVisual;
    private void Start()
    {
        stoveCounter.OnCookingVisual += StoveCounter_OnCookingVisual;
    }

    private void StoveCounter_OnCookingVisual(object sender, StoveCounter.OnCookingVisualEventArgs e)
    {
        if (e.state == StoveCounter.CookeState.Idel || e.state == StoveCounter.CookeState.MeatBurned)
        {
            Hide();
        }
        else
        {
            Show();
        }
    }
    private void Hide()
    {
        foreach (GameObject gameObject in cookingVisual)
        {
            gameObject.SetActive(false);
        }
    }
    private void Show()
    {
        foreach (GameObject gameObject in cookingVisual)
        {
            gameObject.SetActive(true);
        }
    }
}
