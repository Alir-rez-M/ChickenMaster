using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    private AudioSource musicSource;
    private string User_Volume = "User_Volume_Save";

    float volume;
    private void Awake()
    {
        if (Instance != null)
        {
            Instance = null;
        }
        Instance = this;
        musicSource = GetComponent<AudioSource>();
        volume =  PlayerPrefs.GetFloat(User_Volume, 1f);
    }


    private void Update()
    {
        musicSource.volume = volume;    
    }
    public void ChangeMusicVolume()
    {
        volume += 0.1f;

        if (volume > 1f)
        {
            volume = 0;
        }
        PlayerPrefs.SetFloat(User_Volume, volume);
        PlayerPrefs.Save();
    }
    public float GetVolume()
    {
        return volume * 10;
    }
}
