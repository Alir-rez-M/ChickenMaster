using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManagerUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private Transform deliveryTemplates;


    private void Awake()
    {
        deliveryTemplates.gameObject.SetActive(false);
    }
    private void Start()
    {
        DeliveryManager.instance.OnWaitingDelivery += Instance_OnWaitingDelivery;
        DeliveryManager.instance.OnNewDeliveryOrder += Instance_OnNewDeliveryOrder;
    }

    private void Instance_OnNewDeliveryOrder(object sender, System.EventArgs e)
    {
        UpdetedVisual();
    }

    private void Instance_OnWaitingDelivery(object sender, System.EventArgs e)
    {
        UpdetedVisual();
    }

    private void UpdetedVisual()
    {
        foreach (Transform child in container)
        {
            if (child == deliveryTemplates) continue;
            Destroy(child.gameObject);
        }
        foreach (RecipeSO recipeSO in DeliveryManager.instance.GetWaitingDeliveryList())
        {
            Transform deliveryTemplate = Instantiate(deliveryTemplates, container);
            deliveryTemplate.gameObject.SetActive(true);
            deliveryTemplate.transform.GetComponent<DeliveryManagerUISingleVisual>().UpdeteSingleVisual(recipeSO);
        }
    }
}
