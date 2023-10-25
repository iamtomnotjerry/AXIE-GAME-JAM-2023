using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class InventoryScript : MonoBehaviour
{
    private static InventoryScript instance;
    public static InventoryScript MyInstance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<InventoryScript>();
            }
            return instance;
        }
    }
    //for debugging
    [SerializeField] public Item[] items; //change this back to private after debugging
    private void Awake()
    {
        //create, init, use bag for debugging
        Bag bag = (Bag)Instantiate(items[0]); //copy this code to use in item picking
        bag.Initialize(30);
        bag.Use();
    }
}