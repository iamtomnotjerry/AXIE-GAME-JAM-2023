using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

public class SlimeAttackAttack : MonoBehaviour
{
    [SerializeField] Enemy_Stats enemy_Stats;
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    private float tempFloat;
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        tempFloat = enemy_Stats.speed;
    }
    public void Attack(){
        pluck();
    }
    private void pluck(){
        enemy_Stats.speed = 0f;
        skeletonAnimation.loop = false;
        animator.SetTrigger("pluck");
        skeletonAnimation.AnimationName = "attack/melee/normal-attack-01";
    }
    private void Idle(){
        enemy_Stats.speed = tempFloat;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle";
    }
}
