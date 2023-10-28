using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DeleteShop : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    [SerializeField] private ShopDrop shopDrop;
    private void Start()
    {
        shopDrop = GetComponent<ShopDrop>();
    }
    public void RemoveUI()
    {
        //if (shopDrop.canBuy())
        //{
            parent.transform.GetChild(1).gameObject.SetActive(true);
            DestroyImmediate(gameObject);   
        //}
    }
}
