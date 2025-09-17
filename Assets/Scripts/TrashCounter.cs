using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCounter : BaseCounter
{
    public override void Intraction(Player player)
    {
        if (player.HasKitchenObject())
        {
            player.GetKitchenObjectName().DestroySelf();
        }
        else
        {
            Debug.LogError("You Do Not Have ");
        }
    }
}
