using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryCounter : BaseCounter
{
    public override void Intraction(Player player)
    {
        if (!HasKitchenObject())
        {
            if (player.GetKitchenObjectName().TryGetPlate(out PlateObject plateObject))
            {
                
                player.GetKitchenObjectName().DestroySelf();
                DeliveryManager.instance.DeliverPackage(plateObject);
            }
        }
    }
}
