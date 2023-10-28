using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class SlimeNormalAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    [SerializeField] private ParticleSystem gooExplode;

    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
    }
    public void Attack(){
        goosplit();
        }
    private void goosplit(){
        animator.SetTrigger("goosplit");
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/goo-split";
    }
    private void Idle(){
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle";
    }
    private void GooExplode(){
        gooExplode.Play();
    }
}
