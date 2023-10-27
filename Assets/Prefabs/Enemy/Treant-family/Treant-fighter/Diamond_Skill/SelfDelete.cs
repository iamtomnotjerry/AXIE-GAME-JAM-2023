using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDelete : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    [SerializeField] private ShopDrop shopDrop;
    private void Start()
    {
        shopDrop = GetComponent<ShopDrop>();
    }
    public void delete(){
        Destroy(gameObject);
    }
    public void deleteParent(){
        if (shopDrop.canBuy())
        {
            Destroy(parent.gameObject);
        }
    }
}