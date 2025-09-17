using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ContainerCounter : BaseCounter
{
    [SerializeField] private KitchenObjectsSO kitchenObjectsSO;
    public event EventHandler OnAnimate;
    public override void Intraction(Player player)
    {
        if (!player.HasKitchenObject())
        {
            Debug.Log("Interact");
            KitchenObjectName.ResponeKitchenObject(kitchenObjectsSO, player);
            OnAnimate?.Invoke(this, EventArgs.Empty);
        }
    }
}
