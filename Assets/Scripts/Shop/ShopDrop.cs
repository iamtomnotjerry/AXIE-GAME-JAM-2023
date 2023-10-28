using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopDrop : MonoBehaviour
{
    public GameObject weaponSpawner;
    [SerializeField] private GameObject priceText;
    [SerializeField] private GameObject messageBox;
    public void SpawnWeapon()
    {
        if (canBuy())
        {
            Debug.Log("Can buy");
            Instantiate(weaponSpawner, new Vector3(-28f, -0.75f, -3.5f), weaponSpawner.transform.rotation);
        }
        else
        {
            StartCoroutine(GemWarning());
        }
    }

    public bool canBuy()
    {
        int price = int.Parse(priceText.GetComponent<TextMeshProUGUI>().text);
        int gem = FindFirstObjectByType<PlayerCollector>().gemCount;
        if (gem >= price)
        {
            PlayerCollector playerCol = FindFirstObjectByType<PlayerCollector>();
            playerCol.gemCount -= price;
            playerCol.UpdateGem();
            return true;
        }
        return false;
    }

    public IEnumerator GemWarning()
    {
        messageBox.GetComponent<Text>().text = "Not enough gems!";
        messageBox.transform.parent.gameObject.SetActive(true);
        Debug.LogWarning("Help me");
        yield return new WaitForSeconds(0.25f);
        Debug.LogWarning("I'm a robot");
        messageBox.GetComponent<Text>().text = "MUST DEFEAT ALL ENEMIES BEFORE OPENING THE SHOP";
        messageBox.transform.parent.gameObject.SetActive(false);
        Debug.LogWarning("I'm not a robot");
    }
}
