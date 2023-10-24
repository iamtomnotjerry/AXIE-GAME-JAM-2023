using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class openInventory : MonoBehaviour
{
    [SerializeField] GameObject InventoryObj;
    BagScript bagScript;
    private void Start()
    {
        bagScript = InventoryObj.transform.GetChild(0).GetComponent<BagScript>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            bagScript.OpenClose();
        }
    }
}
