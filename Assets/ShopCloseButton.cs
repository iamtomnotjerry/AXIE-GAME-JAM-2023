using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopCloseButton : MonoBehaviour
{
    [SerializeField] private GameObject shopCircle;
    public void ShopClose(){
        shopCircle.GetComponent<shopOpenClose>().ShopClose();
    }
}
