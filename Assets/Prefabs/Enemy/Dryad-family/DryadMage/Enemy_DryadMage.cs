using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Enemy_DryadMage : MonoBehaviour
{
    //Belows are for the Enemy itself
    // [SerializeField] private float health = 5f;
    // [SerializeField] private float attack = 2f;
    // public float speed = 2f;
    // [SerializeField] private float attackRange = 1f;
    // [SerializeField] private float attackRate = 1f;
    [SerializeField] private Enemy_Stats enemy_Stats;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    [SerializeField] private DryadMageAttack enemyAttack;
    [SerializeField] private GameObject[] waypoints;

    //Belows are for getting preference from others
    [SerializeField] private GameObject player;
    [SerializeField] private Slider hpslide;

    //Hidden variables, not to show
    private bool isFlipped = false;
    private bool playerApproached;
    private float cooldown;
    private int index;
    // Start is called before the first frame update
    private void Start()
    {
        //set references
        player = GameObject.FindWithTag("Player");
        //set variables
        cooldown = enemy_Stats.attackRate;
        SkeletonAnimation = gameObject.GetComponent<SkeletonAnimation>();
    }

    // Update is called once per frame
    private void Update()
    {
        playerApproached = (Math.Abs(transform.position.y - player.transform.position.y) <= enemy_Stats.attackRange*0.5) && (Math.Abs(transform.position.x - player.transform.position.x) <= enemy_Stats.attackRange);
        Enemy_movement();
        Enemy_attack_cooldown();            
        if (attackReady) {
            attackReady = false;
            enemyAttack.Attack();
        }    
    }

    private void Enemy_movement(){
        if (Vector2.Distance(transform.position,waypoints[index].transform.position) < .1f){
            index++;
            if (index >= waypoints.Length) index = 0;
        }
        transform.position = Vector2.MoveTowards(transform.position, waypoints[index].transform.position, Time.deltaTime * enemy_Stats.speed);  

        // if (!playerApproached && enemy_Stats.speed >= 0.05f){
        //     transform.position = Vector2.MoveTowards(transform.position, player.transform.position, Time.deltaTime * enemy_Stats.speed); 
        //     SkeletonAnimation.loop = true;
        //     SkeletonAnimation.AnimationName = "action/move-forward";        
        // }
        //Make enemy flip horizontally
        if (!isFlipped && transform.position.x < player.transform.position.x){
            isFlipped = true;
            transform.Rotate(0,180,0);
        }
        if (isFlipped && transform.position.x > player.transform.position.x){
            isFlipped = false;
            transform.Rotate(0,180,0);
        }
    }


    private bool attackReady = false;
    private void Enemy_attack_cooldown(){
        if (cooldown > 0){
            cooldown -= Time.deltaTime;
        }        
        if (playerApproached && cooldown <= 0){
            attackReady = true;
      
            cooldown = enemy_Stats.attackRate;
            //attack currently holding, update later;
        }
    }

    // TO: check enemy current status like dead, buff, debuff
    // DO NOT: put in Update()
    // RETURNING: dead, ...
    private string Enemy_status(){
        if (enemy_Stats.health <= 0f){
            return "dead";
        }
        //Hold for more status later 
        return "";
    }
}
