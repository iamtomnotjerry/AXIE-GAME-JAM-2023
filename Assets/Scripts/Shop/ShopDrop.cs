using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopDrop : MonoBehaviour
{
    public GameObject weaponSpawner;
    [SerializeField] private GameObject priceText;
    public void SpawnWeapon()
    {
        if (canBuy())
        {
            Debug.Log("Can buy");
            Instantiate(weaponSpawner, new Vector3(-28f, -0.75f, -3.5f), weaponSpawner.transform.rotation);
        }
        else
        {
            Debug.LogWarning("Can't buy");
        }
    }

    public bool canBuy()
    {
        int price = int.Parse(priceText.GetComponent<TextMeshProUGUI>().text);
        int gem = FindFirstObjectByType<PlayerCollector>().gemCount;
        if (gem >= price)
        {
            return true;
        }
        return false;
    }
}
