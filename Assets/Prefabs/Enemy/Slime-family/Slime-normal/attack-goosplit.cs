using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAttack_Slime : MonoBehaviour
{
    private Animator animator;
    private SkeletonAnimation skeletonAnimation;
    private void Start(){
        animator = GetComponent<Animator>();
        skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    public void goosplit(){
        animator.SetBool("goosplit", true);
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/goo-split";
        animator.SetBool("goosplit", false);
    }
}
