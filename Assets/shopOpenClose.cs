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
    // void Update()
    // {
    //     GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
    //     if (enemy == null){
    //         Debug.Log("It is safe to shopping");
    //     }
    // }
    private void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("Player")){
            if (EnemyCleared()){
                ShopOpen();
            } else {
                shopUI.transform.GetChild(1).gameObject.SetActive(true);
            }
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
        shopUI.transform.GetChild(1).gameObject.SetActive(false);
    }

    private bool EnemyCleared(){
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null) return true;
        return false;
    }
    
    // public IEnumerator EnemyNotClearedWarning(){
    //     while (true){
    //         Debug.Log("accessed the script");
    //         shopUI.transform.GetChild(1).gameObject.SetActive(true);
    //         yield return new WaitForSeconds(4f);
            
    //         yield break;
    //     }
    //}
}
