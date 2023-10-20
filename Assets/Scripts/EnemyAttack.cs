using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    //-------------------------------------------------------------------//
    // IMPORTANT: THIS SCRIPT NEED TO BE MODIFIED FOR EACH KIND OF ENEMY //
    //-------------------------------------------------------------------//

    // Reference the skills to use below
    // Can be ignored

    // End

    [SerializeField] private EnemyAttack_Slime attack;
    private SkeletonAnimation skeletonAnimation;
    private Animator animator;

    // Start is called before the first frame update
    private void Start()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    //To call in another script, randomly call Attack_n() using switch case;
    public void Attack(){
        int n =1;
        switch(n){
            case 1:
            case 2:
            case 3: Attack_2();
            break;
            case 4:
            case 5: Attack_3();
            break;
            default: Attack_1();
            break;
            
        }
    }
    //Belows are for different attacks, refenrence using GetComponent<>;
    //If not used, call Attack_{n-1}() inside, add void Attack_n(){} if needing more;
    private void Attack_1(){
        attack.goosplit();
    }
    private void Attack_2(){
        attack.goosplit();
    }
    private void Attack_3(){
        attack.goosplit();
    }
    private void Idle(){
        skeletonAnimation.loop = true;
        skeletonAnimation.AnimationName = "action/idle";
        Debug.Log("Idle Called");
    }
}
