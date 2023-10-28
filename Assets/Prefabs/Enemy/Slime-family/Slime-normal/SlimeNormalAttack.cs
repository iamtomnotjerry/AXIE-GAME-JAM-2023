using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class SlimeNormalAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    [SerializeField] private ParticleSystem gooExplode;
    [SerializeField] private Enemy_Stats enemy_Stats;
    private float tempFloat;

    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        tempFloat = enemy_Stats.speed;
    }
    public void Attack(){
        goosplit();
        }
    private void goosplit(){
        enemy_Stats.speed = 0f;
        animator.SetTrigger("goosplit");
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "attack/melee/goo-split";
    }
    private void Idle(){
        enemy_Stats.speed = tempFloat;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
    private void GooExplode(){
        gooExplode.Play();
    }
}
