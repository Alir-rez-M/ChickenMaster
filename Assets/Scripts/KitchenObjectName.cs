using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KitchenObjectName : MonoBehaviour 
{
    [SerializeField] KitchenObjectsSO kitchenObjectsSO;
    [SerializeField] CuttingObjectSO[] cuttingObjectSO;
    private IKitchenObjectParent kitchenObjectParent;
    
    public void SetKitchenObjectParent(IKitchenObjectParent kitchenObjectParent)
    {
        if (this.kitchenObjectParent != null)
        {
            this.kitchenObjectParent.ClearKitchenObject();
        }
        this.kitchenObjectParent = kitchenObjectParent;
        if (kitchenObjectParent.HasKitchenObject())
        {
            Debug.Log("Has Object On It");
        }
        kitchenObjectParent.SetKitchenObjectName(this);
        
        

        transform.parent = kitchenObjectParent.SetPositionForObjectToFollow();
        transform.localPosition = Vector3.zero;
    }
    public IKitchenObjectParent GetkitchenObjectParent()
    {
        return kitchenObjectParent;
    }
    public void DestroySelf ()
    {
        Destroy(gameObject);
    }
    public static void ResponeKitchenObject(KitchenObjectsSO kitchenObjectsSO , IKitchenObjectParent kitchenObjectParent)
    {
        Transform kitchenObject = Instantiate(kitchenObjectsSO.prefab);
        kitchenObject.GetComponent<KitchenObjectName>().SetKitchenObjectParent(kitchenObjectParent);
    }
    public KitchenObjectsSO GetKitchenObjectsSO()
    {
        return kitchenObjectsSO;
    }
    public bool TryGetPlate (out PlateObject plateObject)
    {
        if (this is PlateObject)
        {
             plateObject = this as PlateObject;
            return true;
        }
        else
        {
            plateObject = null;
            return false;
            
        }
    }
}
