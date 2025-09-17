using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{

    public static DeliveryManager instance { private set; get; }
    public event EventHandler OnWaitingDelivery;
    public event EventHandler OnNewDeliveryOrder;
    public event EventHandler OnSuccessfulDeliveryOrder;
    public event EventHandler OnFailedDeliveryOrder;
    [SerializeField] private RecipeListSO recipeListSO;
    [SerializeField] private float newOrderTimerMax;
    [SerializeField] private int maxOrders;
    private List<RecipeSO> waitingDeliverList;
    private float newOrderTimer;
    public float deliveredorders;

    
    
    private void Awake()
    {
        if (instance != null)
        {
            instance = null;
        }
        instance = this;
        waitingDeliverList = new List<RecipeSO>();
    }

    private void Update()
    {
       if (KitchenGameManager.Instance.IsGameStarts())
        {
            newOrderTimer -= Time.deltaTime;

            if (newOrderTimer <= 0)
            {
                newOrderTimer = newOrderTimerMax;
                if (waitingDeliverList.Count < maxOrders)
                {
                    RecipeSO waitingDelivery = recipeListSO.ingredientsList[UnityEngine.Random.Range(0, recipeListSO.ingredientsList.Count)];
                    waitingDeliverList.Add(waitingDelivery);
                    OnWaitingDelivery?.Invoke(this, EventArgs.Empty);
                    Debug.Log(waitingDelivery.recipeName);
                }

            }
        }
    }

    public void DeliverPackage(PlateObject plateObject)
    {
        for (int i = 0; i < waitingDeliverList.Count ; i++)
        {
            RecipeSO waitingOrders = waitingDeliverList[i];

            if (waitingOrders.ingredients.Count == plateObject.GetKitchenObjectSOList().Count)
            {
                bool plateIngredientMatch = true;

                foreach(KitchenObjectsSO watingorder in waitingOrders.ingredients)
                {
                    bool matchBothIngredients = false;
                    foreach(KitchenObjectsSO plateIngredient in plateObject.GetKitchenObjectSOList())
                    {
                        if (watingorder == plateIngredient)
                        {
                            matchBothIngredients = true;
                            break;
                        }
                    }
                    if (!matchBothIngredients)
                    {
                        plateIngredientMatch = false;
                        
                    }
                }
                if(plateIngredientMatch)
                {
                    Debug.Log("Order Deos  Match");
                    deliveredorders++;
                    KitchenGameManager.Instance.IncreaseTime();
                    waitingDeliverList.RemoveAt(i);
                    OnNewDeliveryOrder?.Invoke(this , EventArgs.Empty);
                    OnSuccessfulDeliveryOrder?.Invoke(this , EventArgs.Empty);
                    return;
                }

            }
        }
        OnFailedDeliveryOrder?.Invoke(this , EventArgs.Empty);
    }

    public List<RecipeSO> GetWaitingDeliveryList()
    {
        return waitingDeliverList;
    }

}
