using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class openInventory : MonoBehaviour
{
    [SerializeField] GameObject InventoryObj;
    [SerializeField] GameObject StatisticObj;

    [SerializeField] GameObject HP;
    [SerializeField] GameObject ATK;
    [SerializeField] GameObject DEF;
    [SerializeField] GameObject SPD;

    BagScript bagScript;
    StatScript statScript;
    Player player;
    private void Start()
    {
        bagScript = InventoryObj.transform.GetChild(0).GetComponent<BagScript>();
        statScript = StatisticObj.GetComponent<StatScript>();
        player = FindFirstObjectByType<Player>();
        SPD.GetComponent<TextMeshProUGUI>().text = FindFirstObjectByType<PlayerMovement>().speed.ToString();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (statScript.canvasGroup.alpha == 1)
            {
                statScript.canvasGroup.alpha = 0;
                statScript.canvasGroup.blocksRaycasts = false;
            }
            bagScript.OpenClose();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (bagScript.canvasGroup.alpha == 1)
            {
                bagScript.canvasGroup.alpha = 0;
                bagScript.canvasGroup.blocksRaycasts = false;
            }
            PushStats();
            statScript.OpenClose();
        }
    }
    private void PushStats()
    {
        HP.GetComponent<TextMeshProUGUI>().text = player.currentHealth.ToString() + " / " + player.maxHealth.ToString();
        ATK.GetComponent<TextMeshProUGUI>().text = player.attack.ToString();
        DEF.GetComponent<TextMeshProUGUI>().text = player.defence.ToString();
    }
}
