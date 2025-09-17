using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu()]
public class FriedMeatSO : ScriptableObject
{
    public KitchenObjectsSO unCookedMeat;
    public KitchenObjectsSO CookedMeat;
    public float cookingDuration;
}
