using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Boss : MonoBehaviour
{
    private BossState BossState;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    [SerializeField] private SlimeAttackAttack enemyAttack;

    //Belows are for getting preference from others
    [SerializeField] private GameObject player;
    [SerializeField] private Slider hpslide;

    //Hidden variables, not to show
    private bool isFlipped = false;
    private bool playerApproached;
    private float cooldown;
    // Start is called before the first frame update
    private void Start()
    {
        //set references
        BossState = GetComponent<BossState>();
        player = GameObject.FindWithTag("Player");
        //set variables
        cooldown = BossState.attackRate;
        SkeletonAnimation = gameObject.GetComponent<SkeletonAnimation>();
    }

    // Update is called once per frame
    private void Update()
    {
        playerApproached = Vector2.Distance(transform.position, player.transform.position) <= BossState.attackRange;
        Enemy_movement();
        Enemy_attack();
    }

    private void Enemy_movement()
    {
        //Make enemy move toward player
        if (!playerApproached)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, Time.deltaTime * BossState.speed);
            SkeletonAnimation.loop = true;
            SkeletonAnimation.AnimationName = "action/move-forward";
        }
        //Make enemy flip horizontally
        if (!isFlipped && transform.position.x < player.transform.position.x)
        {
            isFlipped = true;
            transform.Rotate(0, 180, 0);
        }
        if (isFlipped && transform.position.x > player.transform.position.x)
        {
            isFlipped = false;
            transform.Rotate(0, 180, 0);
        }
    }



    private void Enemy_attack()
    {
        if (cooldown > 0)
        {
            cooldown -= Time.deltaTime;
        }
        if (playerApproached && cooldown <= 0)
        {
            enemyAttack.Attack();
            cooldown = BossState.attackRate;
        }
    }
}
