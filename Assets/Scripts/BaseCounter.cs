using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseCounter : MonoBehaviour ,IKitchenObjectParent
{
    public static event EventHandler OnDropObject;
    [SerializeField] Transform respawnPosition;
    private KitchenObjectName kitchenObjectName;
    public virtual void Intraction(Player player)
    {
       

    }
    public virtual void IntractionAlternative(Player player)
    {


    }
    public void SetKitchenObjectName(KitchenObjectName kitchenObjectName)
    {
        this.kitchenObjectName = kitchenObjectName;
        OnDropObject?.Invoke(this , EventArgs.Empty);
    }
    public KitchenObjectName GetKitchenObjectName()
    {
        return kitchenObjectName;
    }
    public void ClearKitchenObject()
    {
        kitchenObjectName = null;
    }
    public bool HasKitchenObject()
    {
        return kitchenObjectName != null;
    }
    public virtual Transform SetPositionForObjectToFollow()
    {
        return respawnPosition;
    }

}
