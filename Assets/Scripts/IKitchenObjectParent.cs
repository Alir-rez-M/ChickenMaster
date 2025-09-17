using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IKitchenObjectParent 
{
    public void SetKitchenObjectName(KitchenObjectName kitchenObjectName);
    public KitchenObjectName GetKitchenObjectName();
    public void ClearKitchenObject();
    public bool HasKitchenObject();
    public Transform SetPositionForObjectToFollow();
}
