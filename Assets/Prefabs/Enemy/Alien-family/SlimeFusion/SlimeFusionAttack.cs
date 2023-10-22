using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class SlimeFusionAttack : MonoBehaviour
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
        //place holder
        }
    
    private void Sweep(){
        animator.SetTrigger("sweep");
        skeletonAnimation.AnimationName = "action/fx-idle";
    }

    private void idle(){
        enemy_Stats.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
}
