using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Droppables : MonoBehaviour
{
    [SerializeField] private Pickupabble[] droppablesArray = new Pickupabble[0];
    [SerializeField] private float[] dropChanceArray = new float[0];

    private void OnValidate()
    {
        if (droppablesArray.Length <= 0)
        {
            Debug.LogWarning(gameObject.name + " droppables has nothing to drop");
        }
    }

    internal void DropRandom()
    {
        for (int i = 0; i < droppablesArray.Length; i++)
        {
            if (dropChanceArray[i] > RandomizeNumber(0, 100))
            {
                Drop(droppablesArray[i]);
            }
        }
    }

    private void Drop(Pickupabble pickupabble)
    {
        Instantiate(pickupabble, transform.position, Quaternion.identity);
    }

    private int RandomizeNumber(int minValue, int maxValue){
        int randomizedChance = Random.Range(minValue,maxValue);
        return randomizedChance;
    }
}
