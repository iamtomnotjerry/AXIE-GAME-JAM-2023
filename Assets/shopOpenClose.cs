using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class shopOpenClose : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;
    // Start is called before the first frame update
    void Start()
    {
        shopUI = GameObject.Find("UI_Shop");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Player")){
            ShopOpen();
        }
    }
    private void OnTriggerExit2D(Collider2D other){
        if(other.CompareTag("Player")){
            ShopClose();
        }
    }

    private void ShopOpen(){
        shopUI.transform.GetChild(0).gameObject.SetActive(true);
    }
    private void ShopClose(){
        shopUI.transform.GetChild(0).gameObject.SetActive(false);
    }
}
