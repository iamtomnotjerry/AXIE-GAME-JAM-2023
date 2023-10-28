using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class shopOpenClose : MonoBehaviour
{
    [SerializeField] private GameObject shopUI;
    [SerializeField] private GameObject gm;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject thePoint;
    private float tempFloat;
    private bool toGetThePoint = false;
    // Start is called before the first frame update
    public List<GameObject> enemySpawners = new List<GameObject>();
    private bool shopNotOut;

    void Start()
    {
        shopUI = GameObject.Find("UI_Shop");
    }

    void Update(){
        if (toGetThePoint){
            player.transform.position = Vector2.MoveTowards(player.transform.position, thePoint.transform.position,Time.deltaTime*5f);
            if (Vector2.Distance(player.transform.position, thePoint.transform.position) <= 0.05f)
                toGetThePoint = false;
        }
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
        player = GameObject.FindGameObjectWithTag("Player");
        if(other.CompareTag("Player")){
            if (EnemyCleared()){
                toGetThePoint = true;
                ShopOpen();
                shopNotOut = true;
            } else {
                shopUI.transform.GetChild(1).gameObject.SetActive(true);
            }    
        }
    }

    private void OnTriggerExit2D(Collider2D other){
        if(other.CompareTag("Player")){
            //Closing the shop make enemmies appear
            if (shopNotOut){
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
            shopNotOut = false;
            shopUI.transform.GetChild(1).gameObject.SetActive(false);
        }
    }

    private void EnemyGradeUp(){

    }

    private void ShopOpen(){
        shopUI.transform.GetChild(0).gameObject.SetActive(true);
        shopUI.transform.GetChild(2).gameObject.SetActive(true);
        tempFloat = player.GetComponent<PlayerMovement>().speed;
        player.GetComponent<PlayerMovement>().speed = 0f;
        //player.transform.position = new Vector2(thePoint.transform.position.x,thePoint.transform.position.y);
    }
    public void ShopClose(){
        player.GetComponent<PlayerMovement>().speed = tempFloat;
        shopUI.transform.GetChild(0).gameObject.SetActive(false);
        shopUI.transform.GetChild(2).gameObject.SetActive(false);
        toGetThePoint = false;
    }

    private bool EnemyCleared(){
        GameObject bossFound = GameObject.FindGameObjectWithTag("Boss");
        GameObject enemyFound = GameObject.FindGameObjectWithTag("Enemy");
        if (enemyFound == null && bossFound == null) return true;
        return false;
    }
}
