using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class Treant : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    private Enemy_TreantFighter enemy_TreantFighter;


    private float floatNumberMemory;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        enemy_TreantFighter = GetComponent<Enemy_TreantFighter>();

        floatNumberMemory = enemy_TreantFighter.speed;
    }
    public void Attack(){
        
        }
    
    private void smash(){
        enemy_TreantFighter.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/normal-attack";
        animator.SetTrigger("smash");
    }
    private void diamond(){
        enemy_TreantFighter.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/scratch-attack";
        animator.SetTrigger("diamond");
    }


    private void idle(){
        enemy_TreantFighter.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
}
