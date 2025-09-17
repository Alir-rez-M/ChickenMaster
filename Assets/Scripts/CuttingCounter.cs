using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounter : BaseCounter , IProgressBar
{
    [SerializeField] KitchenObjectsSO cutTomatoes;
    [SerializeField] CuttingObjectSO[] cuttingObjectSO;
    private float cuttingCount;
    public event EventHandler OnCutAnimation;
    public static event EventHandler OnAnyCut;
    public event EventHandler<IProgressBar.OnProgressBarEventArgs> OnProgressBar;
    


    public override void Intraction(Player player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject() )
            {
                if (HasCuttingObjectSO(player.GetKitchenObjectName().GetKitchenObjectsSO()))
                {
                    player.GetKitchenObjectName().SetKitchenObjectParent(this);
                    cuttingCount = 0;   

                    
                    
                }
                
                
                
                
                
            }
            else
            {
                Debug.Log("Player Does Not Have Object");
            }

        }
        else if (HasKitchenObject() && player.HasKitchenObject())
        {
            Debug.Log("Player Does Not Have Object");
        }
        else
        {
            GetKitchenObjectName().SetKitchenObjectParent(player);
        }

    }
    public override void IntractionAlternative(Player player)
    {
        if (HasKitchenObject() && HasCuttingObjectSO(GetKitchenObjectName().GetKitchenObjectsSO()))
        {
            cuttingCount++;
            

            
            CuttingObjectSO cuttingObjectSO = GetCuttingObjectSO(GetKitchenObjectName().GetKitchenObjectsSO());
            OnCutAnimation?.Invoke(this , EventArgs.Empty);
            OnProgressBar?.Invoke(this, new IProgressBar.OnProgressBarEventArgs
            {
                progress = cuttingCount / cuttingObjectSO.cuttingMax
            });
            OnAnyCut?.Invoke(this , EventArgs.Empty);
            if (cuttingCount == cuttingObjectSO.cuttingMax)
            {
                GetKitchenObjectName().DestroySelf();
                KitchenObjectName.ResponeKitchenObject(cuttingObjectSO.output, this);
            }
            
    
            

        }

    }
    public KitchenObjectsSO GetKitchenOutPut(KitchenObjectsSO kitchenObjectsSO)
    {
        CuttingObjectSO cuttingObjectSO = GetCuttingObjectSO(kitchenObjectsSO);
        if (cuttingObjectSO != null)
        {
            return cuttingObjectSO.output;
        }
        else
        {
            return null;
        }
    }
    public bool HasCuttingObjectSO(KitchenObjectsSO kitchenObjectsSO)
    { 
        foreach (CuttingObjectSO cutedObject in cuttingObjectSO)
        {
            if (cutedObject.input == kitchenObjectsSO)
            {
                return true;
            }
        }
        return false;
    }
    private CuttingObjectSO GetCuttingObjectSO (KitchenObjectsSO kitchenObjectsSO)
    {
        foreach (CuttingObjectSO cutedObject in cuttingObjectSO)
        {
            if (cutedObject.input == kitchenObjectsSO)
            {
                return cutedObject;
            }
        }
        return null;
    }


}
