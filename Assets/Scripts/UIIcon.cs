using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIIcon : MonoBehaviour
{
    [SerializeField] Image uiIcon;

    public void GetUiSprite(KitchenObjectsSO kitchenObjectsSO)
    {
        uiIcon.sprite = kitchenObjectsSO.sprite;
    }
}
