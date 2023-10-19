using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class EnemyAttack_Slime_1 : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void goosplit(){
        animator.SetBool("goosplit", true);
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/goo-split";
        animator.SetBool("goosplit", false);
    }
}
