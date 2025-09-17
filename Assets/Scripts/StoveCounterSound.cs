using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterSound : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    private AudioSource audioSource;


    private void Start()
    {
        stoveCounter.OnSoundEffect += StoveCounter_OnSoundEffect1; ;
        audioSource = GetComponent<AudioSource>();
    }

    private void StoveCounter_OnSoundEffect1(object sender, StoveCounter.OnCookingVisualEventArgs e)
    {
        if (e.state == StoveCounter.CookeState.FryingMeat || e.state == StoveCounter.CookeState.FriedMeat)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }
    }

    private void StoveCounter_OnSoundEffect(object sender, System.EventArgs e)
    {
        
    }
}

