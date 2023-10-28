using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEditor;

public class Boss : MonoBehaviour
{

    private BossState BossState;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    [SerializeField] private SlimeAttackAttack enemyAttack;

    //Belows are for getting preference from others
    [SerializeField] private GameObject player;
    [SerializeField] private Slider hpslide;

    [Header("Boss Stats")]
    // Reference to the health slider GameObject
    //private Slider slider;// The health slider
    [SerializeField] public float currentHealth = 0f;  // Current health of the player
    [SerializeField] public float maxHealth = 1500f;    // Maximum health of the player
    //public float attackRate = 2f;
    //public float cooldown = 0; 
    [SerializeField] public float attack;
    [SerializeField] private float defence;
    [SerializeField] private float speed;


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
        attack = player.GetComponent<Player>().attack * 1.2f;
        defence = player.GetComponent<Player>().defence * 1.2f;
        maxHealth = player.GetComponent<Player>().maxHealth * 10;
        currentHealth = maxHealth;
        speed = player.GetComponent<PlayerMovement>().speed * 0.8f;
        transform.GetChild(0).GetChild(0).gameObject.SetActive(true);
        transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
    }

    // Update is called once per frame
    private void Update()
    {
        playerApproached = Vector2.Distance(transform.position, player.transform.position) <= BossState.attackRange;
        Enemy_movement();
        //Enemy_attack();
    }

    private void Enemy_movement()
    {
        //Make enemy move toward player
        if (!playerApproached)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, Time.deltaTime * speed * 0.8f);
            SkeletonAnimation.loop = true;
            SkeletonAnimation.AnimationName = "action/run";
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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("itemSword"))
        {
            float playerDamage = player.GetComponent<Player>().attack;
            float SwordDamage = player.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.GetComponent<swordAttack>().SwordDamage;
            BossTakeDamage(playerDamage + SwordDamage);
        }
    }

    private void BossTakeDamage(float damage)
    {
        damage -= defence;
        currentHealth -= (damage >= 0f) ? damage : 0f;
    }

    /*private void Enemy_attack()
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
    }*/
}
