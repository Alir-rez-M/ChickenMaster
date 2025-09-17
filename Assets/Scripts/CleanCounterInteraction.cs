using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class CleanCounterInteraction : BaseCounter 
{
    [SerializeField] KitchenObjectsSO kitchenObjectsSO;
    private KitchenObjectName kitchenObjectName;
    
    // Update is called once per frame
    public override void Intraction(Player player)
    {
        if (!HasKitchenObject())
        {
            if (player.HasKitchenObject())
            {
                player.GetKitchenObjectName().SetKitchenObjectParent(this);
            }
            else
            {
                Debug.Log("Player Does Not Have Object");
            }

        }
        else 
        {
           
            if (HasKitchenObject())
            {
                if (player.HasKitchenObject())
                {
                    if (player.GetKitchenObjectName().TryGetPlate(out PlateObject plateObject))
                    {
                        if (plateObject.TryGetIngredients(GetKitchenObjectName().GetKitchenObjectsSO()))
                        {

                            GetKitchenObjectName().DestroySelf();
                        }

                    }
                    if (GetKitchenObjectName().TryGetPlate(out plateObject))
                    {
                        if (plateObject.TryGetIngredients(player.GetKitchenObjectName().GetKitchenObjectsSO()))
                        {
                            player.GetKitchenObjectName().DestroySelf();
                        }
                    }
                    

                }
                else
                {
                    GetKitchenObjectName().SetKitchenObjectParent(player);
                }
            }
            


        }
        
        
    }
    
}
