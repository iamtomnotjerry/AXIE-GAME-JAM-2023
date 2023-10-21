using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class WolfAquaticAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;

    [SerializeField] private ParticleSystem bullet;

    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
    }
    public void Attack(){
        cast();
        }
    
    private void cast(){
        skeletonAnimation.loop = false;
        skeletonAnimation.AnimationName = "defense/high-cast";
        animator.SetTrigger("spray");
    }

    private void idle(){
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }

    private void Bullet(){
        bullet.Play();
    }
}
