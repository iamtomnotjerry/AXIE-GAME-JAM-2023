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
    [SerializeField] private Item[] items;
    private void Awake()
    {
        //create, init, use bag for debugging
        Bag bag = (Bag)Instantiate(items[0]);
        bag.Initialize(30);
        bag.Use();
    }
}
