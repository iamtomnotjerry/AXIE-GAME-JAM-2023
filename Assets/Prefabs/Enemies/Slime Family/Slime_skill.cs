using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class Skill : MonoBehaviour
{
    private Animator animator;
    private SkeletonAnimation skeletonAnimation;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Attack(){

    }
    private void Goosplit(){
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/goo-split";
        animator.SetTrigger("goosplit");
    }
    private void Idle(){
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
        animator.ResetTrigger("goosplit");
        animator.SetTrigger("idle");
    }
}
