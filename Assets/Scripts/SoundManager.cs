using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    [SerializeField] private AudioClipSO soundEffects;

    private string User_SoundEffect_Volume = "User_SoundEffect_Volume";

    private float volume;

    private void Awake()
    {
        if (Instance != null)
        {
            Instance = null;
        }
        Instance = this;

        volume = PlayerPrefs.GetFloat(User_SoundEffect_Volume, 1f);
    }

    private void Start()
    {
        DeliveryManager.instance.OnSuccessfulDeliveryOrder += Instance_OnSuccessfulDeliveryOrder;
        DeliveryManager.instance.OnFailedDeliveryOrder += Instance_OnFailedDeliveryOrder;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        Player.Instance.OnPickupObject += Instance_OnPickupObject;
        BaseCounter.OnDropObject += BaseCounter_OnDropObject;
    }

    private void BaseCounter_OnDropObject(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter = (BaseCounter)sender;
        PlaySoundEffects(soundEffects.objectDrop, baseCounter.transform.position, 1);
    }

    private void Instance_OnPickupObject(object sender, System.EventArgs e)
    {
        Player player = (Player)sender;
        PlaySoundEffects(soundEffects.objectPickup, player.transform.position, 1);
    }

    private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
    {
        CuttingCounter cuttingCounter = (CuttingCounter)sender;
        PlaySoundEffects(soundEffects.chopSound, cuttingCounter.transform.position, 1f);
    }

    private void Instance_OnFailedDeliveryOrder(object sender, System.EventArgs e)
    {
        DeliveryManager deliveryManager = DeliveryManager.instance;
        PlaySoundEffects(soundEffects.deliverFailde, deliveryManager.transform.position, 1f);
    }

    private void Instance_OnSuccessfulDeliveryOrder(object sender, System.EventArgs e)
    {
        DeliveryManager deliveryManager = sender as DeliveryManager;
        PlaySoundEffects(soundEffects.deliverSuccess, deliveryManager.transform.position, 1f);
    }

    private void PlaySoundEffects(AudioClip audioClip , Vector3 position , float volumeMulti)
    {
        AudioSource.PlayClipAtPoint(audioClip , position , volumeMulti * volume); 
    }
    private void PlaySoundEffects(List<AudioClip> audioClip, Vector3 position, float volumeMulti)
    {
        AudioSource.PlayClipAtPoint(audioClip[Random.Range(0 , audioClip.Count)], position, volumeMulti* volume);
    }
    public  void PlayPlayerSound( Vector3 position, float volumeMulti)
    {
        PlaySoundEffects(soundEffects.footSteps , position , volumeMulti * volume);
    }


    public void ChangeSo8undEffectVolume()
    {
        volume += 0.1f;


        if (volume > 1)
        {
            volume = 0;
        }
        PlayerPrefs.SetFloat(User_SoundEffect_Volume, volume);
        PlayerPrefs.Save();
    }
    public float GetVolume()
    {
        return volume * 10;
    }
}
