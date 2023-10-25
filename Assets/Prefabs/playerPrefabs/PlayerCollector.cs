using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    [SerializeField] private InventoryScript inventoryScript;
    [SerializeField] private BagScript bagScript;
    [SerializeField] private SlotScript slotScript;

    public int appleCount = 0;
    public int gemCount = 0;

    private void Awake()
    {
        inventoryScript = FindFirstObjectByType<InventoryScript>();
        bagScript = FindFirstObjectByType<BagScript>();
        slotScript = FindFirstObjectByType<SlotScript>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Apple"))
        {
            Destroy(other.gameObject);
            appleCount++;
            Debug.Log("Apple count is " + appleCount);

            Bag bag = (Bag)Instantiate(inventoryScript.items[0]);
            bag.Initialize(30);
            bagScript.AddItem(bag);
            Debug.Log("Added Apple");
        }

        // Gem 
        if (other.gameObject.CompareTag("Gem"))
        {
            Destroy(other.gameObject);
            gemCount++;
            Debug.Log("Gem count is " + gemCount);

            Bag bag = (Bag)Instantiate(inventoryScript.items[0]);
            bag.Initialize(30);
            bagScript.AddItem(bag);
            Debug.Log("Added Apple");
        }
    }
    
}
