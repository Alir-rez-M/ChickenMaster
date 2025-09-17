using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
    [SerializeField] GameObject  counterProgressBar;
    [SerializeField] Image[] images;
    IProgressBar progressBar;
    private void Start()
    {
        progressBar = counterProgressBar.GetComponent<IProgressBar>();
        progressBar.OnProgressBar += CuttingCounter_OnProgressBar;
        Hide();
    }

    private void CuttingCounter_OnProgressBar(object sender, IProgressBar.OnProgressBarEventArgs e)
    { 
        
        foreach (Image image in images)
        {
            image.fillAmount = e.progress;
            
        }
        if (e.progress == 0f || e.progress >= 1 )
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
        gameObject.SetActive(false);
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }


} 
