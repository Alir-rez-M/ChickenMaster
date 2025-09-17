using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateObjectUI : MonoBehaviour
{
    [SerializeField] private PlateObject plateObject;

    [SerializeField] private Transform plateUI;


    private void Awake()
    {
        plateUI.gameObject.SetActive(false);    
    }
    private void Start()
    {
        plateObject.OnComplteteVisual += PlateObject_OnComplteteVisual;
    }

    private void PlateObject_OnComplteteVisual(object sender, PlateObject.OnComplteteVisualEventArgs e)
    {
        foreach (Transform child in transform)
        {
            if (child == plateUI) continue;
            Destroy(child.gameObject);
        }
        foreach (KitchenObjectsSO kitchenObjectsSO in plateObject.GetKitchenObjectSOList())
        {
            Transform plateUIIcon = Instantiate(plateUI, transform);
            plateUIIcon.gameObject.SetActive(true);
            plateUIIcon.transform.GetComponent<UIIcon>().GetUiSprite(kitchenObjectsSO);




        }
    }
}
