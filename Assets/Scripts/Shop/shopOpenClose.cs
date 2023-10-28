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
            
        }
    }

    private void OnTriggerExit2D(Collider2D other){
        if(other.CompareTag("Player")){
            //Closing the shop make enemmies appear
            if (shopOpening){
                if (gm.GetComponent<EnemyGrade>().currentGradePhase < enemySpawners.Count){
                    enemySpawners[gm.GetComponent<EnemyGrade>().currentGradePhase].gameObject.GetComponent<spawnerEnemyScript>().Spawn();
                    try{
                        enemySpawners[gm.GetComponent<EnemyGrade>().currentGradePhase - 1].gameObject.GetComponent<spawnerEnemyScript>().Spawn();
                    } catch (Exception ex) {
                        Debug.LogException(ex, this);
                    }
                    gm.GetComponent<EnemyGrade>().currentGradePhase ++;
                }
                else if (gm.GetComponent<EnemyGrade>().currentGradePhase >= enemySpawners.Count ){
                gm.GetComponent<GM>().spawnBoss();
                gm.GetComponent<EnemyGrade>().currentGradePhase = enemySpawners.Count - 2;
            }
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
        GameObject bossFound = GameObject.FindGameObjectWithTag("Boss");
        GameObject enemyFound = GameObject.FindGameObjectWithTag("Enemy");
        if (enemyFound == null && bossFound == null) return true;
        return false;
    }
}
