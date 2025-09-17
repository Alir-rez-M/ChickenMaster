using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesVisual : MonoBehaviour
{
    [SerializeField] private PlatesCounter platesCounter;
    [SerializeField] private Transform respawnPosition;
    [SerializeField] private Transform plateVisual;

    private List<GameObject> plates;
    private void Start()
    {
        platesCounter.OnRespawnObject += PlatesCounter_OnRespawnObject;
        platesCounter.OnDestroyObject += PlatesCounter_OnDestroyObject;
        plates = new List<GameObject>();
    }

    private void PlatesCounter_OnDestroyObject(object sender, System.EventArgs e)
    {
        int lastPlateIndex = plates.Count - 1;
        GameObject lastPlate = plates[lastPlateIndex];
        plates.Remove(lastPlate);
        Destroy(lastPlate);
        
    }

    private void PlatesCounter_OnRespawnObject(object sender, System.EventArgs e)
    {
        Transform respawnObject = Instantiate(plateVisual, respawnPosition);
        float objectOffset = 0.1f;
        respawnObject.localPosition = new Vector3(0, plates.Count * objectOffset, 0);
        plates.Add(respawnObject.gameObject);
    }
}
