using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCompltetVisual : MonoBehaviour
{
    [SerializeField] private PlateObject plateObject;
    [Serializable]  struct ValidCompleteVisual
    {
        public KitchenObjectsSO kitchenObjectsSO;
        public GameObject correctVisual;

    }
    [SerializeField] List<ValidCompleteVisual> validCompleteVisuals = new List<ValidCompleteVisual>();
    private void Start()
    {
        plateObject.OnComplteteVisual += PlateObject_OnComplteteVisual;
        foreach (var visual in validCompleteVisuals)
        {
            
                visual.correctVisual.SetActive(false);
            
        }
    }

    private void PlateObject_OnComplteteVisual(object sender, PlateObject.OnComplteteVisualEventArgs e)
    {
        foreach (var visual in validCompleteVisuals)
        {
            if (e.kitchenObjectsSO == visual.kitchenObjectsSO)
            {
                visual.correctVisual.SetActive(true);
            }
        }
    }
}
