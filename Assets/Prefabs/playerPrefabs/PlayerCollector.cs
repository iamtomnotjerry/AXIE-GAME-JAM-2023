using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerCollector : MonoBehaviour
{
    [SerializeField] private InventoryScript inventoryScript;
    [SerializeField] private BagScript bagScript;

    private TextMeshProUGUI gemsText;

    public int appleCount = 0;
    public int gemCount = 0;

    private void Awake()
    {
        inventoryScript = FindFirstObjectByType<InventoryScript>();
        bagScript = FindFirstObjectByType<BagScript>();
        gemsText = GameObject.Find("Gems Text").GetComponent<TextMeshProUGUI>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Apple collection
        if (other.gameObject.CompareTag("Apple"))
        {
            Destroy(other.gameObject);
            appleCount++;

            Apple apple = (Apple)Instantiate(inventoryScript.items[1]);
            bagScript.AddItem(apple);
        }

        // Gem collection
        if (other.gameObject.CompareTag("Gem"))
        {
            Destroy(other.gameObject);
            gemCount++;
            UpdateGem();
            //Bag bag = (Bag)Instantiate(inventoryScript.items[0]);
            //bag.Initialize(30);
            //bagScript.AddItem(bag);
            //Debug.Log("Added Apple");
        }
    }

    public void UpdateGem()
    {
        gemsText.text = ": " + gemCount.ToString();
    }
    
}
