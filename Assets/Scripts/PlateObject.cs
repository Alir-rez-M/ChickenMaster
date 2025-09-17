using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateObject : KitchenObjectName
{
    private List<KitchenObjectsSO> kitchenObjectSOList;
    [SerializeField] private List<KitchenObjectsSO> validKitchenObjectsSOs;
    public event EventHandler<OnComplteteVisualEventArgs> OnComplteteVisual;
    public class OnComplteteVisualEventArgs : EventArgs
    {
        public KitchenObjectsSO kitchenObjectsSO;
    }
    private void Start()
    {
        kitchenObjectSOList = new List<KitchenObjectsSO>();
        Debug.Log("HIII");
    }
    public bool TryGetIngredients(KitchenObjectsSO kitchenObjectsSO)
    {
        if (!validKitchenObjectsSOs.Contains(kitchenObjectsSO))
        {
            return false;
        }
        if (kitchenObjectSOList.Contains(kitchenObjectsSO))
        {
            return false;
        }
        else
        {
            kitchenObjectSOList.Add(kitchenObjectsSO);
            OnComplteteVisual?.Invoke(this, new OnComplteteVisualEventArgs
            {
                kitchenObjectsSO = kitchenObjectsSO
            });
            return true;
        }
    }
    public List<KitchenObjectsSO> GetKitchenObjectSOList()
    {
        return kitchenObjectSOList;
    }
}
