using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Enemy_SlimeAttack : MonoBehaviour
{
    //Belows are for the Enemy itself
    // [SerializeField] private float health = 5f;
    // [SerializeField] private float attack = 2f;
    // [SerializeField] private float speed = 2f;
    // [SerializeField] private float attackRange = 2f;
    // [SerializeField] private float attackRate = 1f;
    private Enemy_Stats enemy_Stats;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    [SerializeField] private SlimeAttackAttack enemyAttack;

    //Belows are for getting preference from others
    [SerializeField] private GameObject player;
    [SerializeField] private Slider hpslide;

    //Hidden variables, not to show
    private bool isFlipped = false;
    private bool playerApproached;
    private float cooldown;
    // Start is called before the first frame update
    private void Start()
    {

        //set references
        enemy_Stats = GetComponent<Enemy_Stats>();
        player = GameObject.FindWithTag("Player");
        //set variables
        cooldown = enemy_Stats.attackRate;
        SkeletonAnimation = gameObject.GetComponent<SkeletonAnimation>();
        enemy_Stats.GetComponent<Enemy_Stats>().attack /= 2f;
    }

    // Update is called once per frame
    private void Update()
    {
        playerApproached = Math.Abs(transform.position.x - player.transform.position.x) <= enemy_Stats.attackRange && Math.Abs(transform.position.y - player.transform.position.y) <= enemy_Stats.attackRange*0.2;        Enemy_movement();
        
         Enemy_attack();
    }

    private void Enemy_movement()
    {
        //Make enemy move toward player
        if (!playerApproached && enemy_Stats.speed >= 0.5f)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, Time.deltaTime * enemy_Stats.speed);
            SkeletonAnimation.loop = true;
            SkeletonAnimation.AnimationName = "action/move-forward";
        }
        //Make enemy flip horizontally
        if (!isFlipped && transform.position.x < player.transform.position.x)
        {
            isFlipped = true;
            transform.Rotate(0, 180, 0);
        }
        if (isFlipped && transform.position.x > player.transform.position.x)
        {
            isFlipped = false;
            transform.Rotate(0, 180, 0);
        }
    }



    private void Enemy_attack()
    {
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }


        if (playerApproached && cooldown <= 0)
        {
            enemyAttack.Attack();
            cooldown = enemy_Stats.attackRate;
            //attack currently holding, update later;
        }
    }

    // TO: check enemy current status like dead, buff, debuff
    // DO NOT: put in Update()
    // RETURNING: dead, ...
    // private string Enemy_status()
    // {
    //     if (enemy_Stats.health <= 0f)
    //     {
    //         return "dead";
    //     }
    //     //Hold for more status later 
    //     return "";
    // }
    // public void TakeDamage(float dmg)
    // {
    //     health -= dmg;
    //     Debug.Log("Enemy Health: " + health);
    //     if (health <= 0)
    //     {
    //         Destroy(gameObject);
    //     }
    // }
}
