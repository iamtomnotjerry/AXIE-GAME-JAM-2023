using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class TreantFighterAttack : MonoBehaviour
{
    [SerializeField] GameObject diamond_attack;

    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    [SerializeField] private Enemy_Stats enemy_Stats;
    [SerializeField] private Enemy_TreantFighter enemy_TreantFighter;


    private float floatNumberMemory;
    private bool idling = true;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        floatNumberMemory = enemy_Stats.speed;
    }
    public void Attack(){
        if (idling == true){
            int n = Random.Range(1,6);
            switch(n){
                case 1 : diamond(); break;
                default : smash(); break;
            }
        }
    }
    
    private void smash(){
        idling = false;
        enemy_Stats.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/normal-attack";
        animator.ResetTrigger("diamond");
        animator.SetTrigger("smash");
    }
    private void diamond(){
        idling = false;
        enemy_Stats.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/ranged/cast-multi";
        animator.ResetTrigger("smash");
        animator.SetTrigger("diamond");
        Instantiate(diamond_attack, enemy_TreantFighter.player.transform.position, transform.rotation);
    }


    private void idle(){
        enemy_Stats.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
        idling = true;
    }
}
