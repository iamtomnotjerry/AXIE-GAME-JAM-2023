using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class WolfAquaticAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    private Enemy_WolfAquatic enemy_WolfAquatic;
    [SerializeField] Enemy_Stats enemy_Stats;

    [SerializeField] private ParticleSystem bullet;

    private float floatNumberMemory;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        enemy_WolfAquatic = GetComponent<Enemy_WolfAquatic>();

        floatNumberMemory = enemy_Stats.speed;
    }
    public void Attack(){
        cast();
        }
    
    private void cast(){
        enemy_Stats.speed = 0f;
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "defense/high-cast";
        animator.SetTrigger("spray");
    }

    private void idle(){
        enemy_Stats.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }

    private void Bullet(){
        bullet.Play();
    }
}
