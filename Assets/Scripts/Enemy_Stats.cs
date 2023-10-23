using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy_Stats : MonoBehaviour
{
    [SerializeField] private float currentHealth = 0f;  // Current health of the player
    [SerializeField] public float health = 5f;
    [SerializeField] public float attack = 2f;
    [SerializeField] public float speed = 2f;
    [SerializeField] public float attackRange = 1f;
    [SerializeField] public float attackRate = 1f;
    [SerializeField] private GameObject healthSlider;    // Reference to the health slider GameObject
    private float expAmount = 20;


    void Start()
    {
        currentHealth = health;  // Initialize health
    }

    void Update()
    {
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        Debug.Log("Enemy Health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            GetComponent<LootBag>().InstantiateLoot(transform.position);
            ExperienceManager.Instance.AddExperience(expAmount);
        }
    }
}
