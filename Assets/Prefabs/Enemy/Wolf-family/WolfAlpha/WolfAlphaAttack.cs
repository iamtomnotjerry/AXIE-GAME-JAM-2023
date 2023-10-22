using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class WolfAlphaAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    private Enemy_WolfAlpha enemy_WolfAlpha;


    private float floatNumberMemory;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        enemy_WolfAlpha = GetComponent<Enemy_WolfAlpha>();

        floatNumberMemory = enemy_WolfAlpha.speed;
    }
    public void Attack(){
        scratch();
        }
    
    private void scratch(){
        enemy_WolfAlpha.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/scratch-attack";
        animator.SetTrigger("scratch");
    }

    private void idle(){
        enemy_WolfAlpha.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
}
