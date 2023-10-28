using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossState : MonoBehaviour
{
    private Player bossStats; // Confusing, but this holds the boss Stats
    [SerializeField] public float currentHealthBoss = 0f;  
    [SerializeField] public float maxHealthBoss = 5f;
    [SerializeField] public float attackBoss = 2f;
    [SerializeField] public float speedBoss = 2f;
    [SerializeField] public float attackRange = 1f;
    [SerializeField] public float attackRate = 1f;
    private float expAmount = 20;
    private int enemyKilled;

    void Start()
    {
        bossStats = GameObject.FindWithTag("Boss").GetComponent<Player>();
        speedBoss = GameObject.FindWithTag("GameController").GetComponent<GM>().speedBoss;
        maxHealthBoss = bossStats.maxHealth;
        attackBoss = bossStats.attack;
        currentHealthBoss = maxHealthBoss;  // Initialize health
    }

    void Update()
    {
    }
}
