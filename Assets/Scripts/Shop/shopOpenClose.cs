using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class shopOpenClose : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;
    [SerializeField] private GameObject gm;
    // Start is called before the first frame update
    public List<GameObject> enemySpawners = new List<GameObject>();
    private bool shopOpening;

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
            if (gm.GetComponent<EnemyGrade>().currentGradePhase > 4){
                gm.GetComponent<EnemyGrade>().currentGradePhase = 4;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other){
        if(other.CompareTag("Player")){
            //Closing the shop make enemmies appear
            if (shopOpening){
                enemySpawners[gm.GetComponent<EnemyGrade>().currentGradePhase].gameObject.GetComponent<spawnerEnemyScript>().SpawnEnemy();

                try{
                    enemySpawners[gm.GetComponent<EnemyGrade>().currentGradePhase - 1].gameObject.GetComponent<spawnerEnemyScript>().SpawnEnemy();
                } catch (Exception ex) {
                    Debug.LogException(ex, this);
                }
                gm.GetComponent<EnemyGrade>().currentGradePhase ++;
            }
            ShopClose();
        }
    }

    private void EnemyGradeUp(){

    }

    private void ShopOpen(){
        shopUI.transform.GetChild(0).gameObject.SetActive(true);
        shopOpening = true;
    }
    private void ShopClose(){
        shopUI.transform.GetChild(0).gameObject.SetActive(false);
        shopUI.transform.GetChild(1).gameObject.SetActive(false);
        shopOpening = false;
    }

    private bool EnemyCleared(){
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null) return true;
        return false;
    }
}
