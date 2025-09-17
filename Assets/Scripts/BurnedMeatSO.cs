using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu()]
public class BurnedMeatSO : ScriptableObject
{
    public KitchenObjectsSO cookedMeat;
    public KitchenObjectsSO burnedMeat;
    public float burnedMeatDuration;
}
