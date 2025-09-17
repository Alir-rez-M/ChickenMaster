using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] SoundManager soundManager;
    float footSoundTimer;
    float footSoundTimerMax = 0.1f;

    private void Update()
    {
        footSoundTimer -= Time.deltaTime;

        if (footSoundTimer <= 0)
        {
            footSoundTimer = footSoundTimerMax;
            if (Player.Instance.IsWalking())
            {
                soundManager.PlayPlayerSound(Player.Instance.transform.position , 10000);
            }

        }
    }
}
