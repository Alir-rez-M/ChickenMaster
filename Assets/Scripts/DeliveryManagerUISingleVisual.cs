using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerUISingleVisual : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipe;
    [SerializeField] private Transform iconTemplate;
    [SerializeField] private Transform icons;


    private void Awake()
    {
        icons.gameObject.SetActive(false);
    }


    public void UpdeteSingleVisual(RecipeSO recipeSO)
    {
        
        recipe.text = recipeSO.recipeName;
        foreach(Transform child in iconTemplate)
        {
            if (child == icons) continue;
            Destroy(child.gameObject);
        }

        foreach(KitchenObjectsSO kitchenObjectsSO in recipeSO.ingredients)
        {
            Transform icon = Instantiate(icons, iconTemplate);
            icon.gameObject.SetActive(true);
            icon.transform.GetComponent<Image>().sprite = kitchenObjectsSO.sprite;
        }


        
    }
}
