using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class WolfAlphaAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    [SerializeField] Enemy_Stats enemy_Stats;
    private float floatNumberMemory;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        floatNumberMemory = enemy_Stats.speed;
    }
    public void Attack(){
        scratch();
        }
    
    private void scratch(){
        enemy_Stats.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/scratch-attack";
        animator.SetTrigger("scratch");
    }

    private void idle(){
        enemy_Stats.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
}
