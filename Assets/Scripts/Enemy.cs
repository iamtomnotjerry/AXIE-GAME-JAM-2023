using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Video;

public class Enemy : MonoBehaviour
{
    //Belows are for the Enemy itself
    [SerializeField] private float health = 5f;
    [SerializeField] private float attack = 2f;
    [SerializeField] private float speed = 2f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;

    //Belows are for getting preference from others
    [SerializeField] private GameObject player;

    //Hidden variables, not to show
    private bool isFlipped = false;
    private bool playerApproached;
    // Start is called before the first frame update
    private void Start()
    {
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    private void Update()
    {
        playerApproached = Vector2.Distance(transform.position, player.transform.position) <= attackRange;
        Enemy_movement();
        Enemy_attack();
    }

    private void Enemy_movement(){
        //Make enemy move toward player
        if (!playerApproached){
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, Time.deltaTime * speed); 
            SkeletonAnimation.loop = true;
            SkeletonAnimation.AnimationName = "action/move-forward";        
        }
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

    private void Enemy_attack(){
        if (playerApproached){
            SkeletonAnimation.AnimationName = "attack/melee/goo-split";
            //attack currently holding, update later;
        }
    }

    // TO: check enemy current status like dead, buff, debuff
    // DO NOT: put in Update()
    // RETURNING: dead, ...
    private string Enemy_status(){
        if (health <= 0f){
            return "dead";
        }
        //Hold for more status later
        return "";
    }
}
