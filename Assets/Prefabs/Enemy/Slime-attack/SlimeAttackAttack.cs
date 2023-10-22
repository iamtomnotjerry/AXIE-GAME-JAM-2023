using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

public class SlimeAttackAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;


    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
    }
    public void Attack(){
        pluck();
        }
    private void pluck(){
        skeletonAnimation.loop = false;
        animator.SetTrigger("pluck");
        skeletonAnimation.AnimationName = "attack/melee/normal-attack-01";
    }
    private void Idle(){
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle";
    }
}
