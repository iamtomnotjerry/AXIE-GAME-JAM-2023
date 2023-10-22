using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class DryadMageAttack : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;
    [SerializeField] Enemy_Stats enemy_Stats;
    [SerializeField] GameObject upSpark;
    private Vector2 truePosition;
    private float floatNumberMemory;
    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
        floatNumberMemory = enemy_Stats.speed;
        truePosition = transform.TransformPoint(0,0,0);
    }
    public void Attack(){
        UpSpark();
        }
    
    private void UpSpark(){
        Instantiate(upSpark,new Vector2(transform.position.x+2,transform.position.y+2), upSpark.transform.rotation);
    }

    private void idle(){
        enemy_Stats.speed = floatNumberMemory;
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle/normal";
    }
}
