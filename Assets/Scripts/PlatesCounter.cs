using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounter : BaseCounter
{
    [SerializeField] private KitchenObjectsSO plate;
    private float spawnTimer;
    private float spawnTimerMax = 4f;
    private float spawnObject;
    private float spawnObjectMax = 4f;
    public event EventHandler OnRespawnObject;
    public event EventHandler OnDestroyObject;
    private void Update()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer > spawnTimerMax )
        {
            spawnTimer = 0;
            if (spawnObject < spawnObjectMax)
            {
                spawnObject++;
                OnRespawnObject?.Invoke(this , EventArgs.Empty);
            }
        }

    }
    public override void Intraction(Player player)
    {
        if (!player.HasKitchenObject())
        {
            if (spawnObject <= spawnObjectMax)
            {
                KitchenObjectName.ResponeKitchenObject(plate, player);
                spawnObject--;
                OnDestroyObject?.Invoke(this , EventArgs.Empty);
            }
        }
    }
}
