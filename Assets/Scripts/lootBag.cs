using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootBag : MonoBehaviour
{
    public GameObject droppedItemPrefab;
    public List<Loot> lootList = new List<Loot>();

    string GetDroppedItem()
    {
        int randomNumber = Random.Range(1, 101);
        List<string> possibleItems = new List<string>();
        foreach (Loot item in lootList)
        {
            if (randomNumber <= item.dropChance)
            {
                possibleItems.Add(item.lootName);
            }
        }
        if (possibleItems.Count > 0)
        {
            return possibleItems[Random.Range(0, possibleItems.Count)];
        }
        return null;
    }

    public void InstantiateLoot(Vector3 spawnPosition)
    {
        string droppedItemName = GetDroppedItem();
        if (droppedItemName != null)
        {
            GameObject lootGameObject = Instantiate(droppedItemPrefab, spawnPosition, Quaternion.identity);
            lootGameObject.GetComponent<SpriteRenderer>().sprite = lootList.Find(item => item.lootName == droppedItemName).lootSprite;

            // Set the tag based on the loot name
            lootGameObject.tag = droppedItemName;
        }
    }
}