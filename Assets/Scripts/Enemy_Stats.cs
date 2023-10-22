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

    private Slider slider;       // The health slider

    void Start()
    {
        currentHealth = health;  // Initialize health
        healthSlider = GameObject.FindGameObjectWithTag("HealthEnemyBar"); // Find the health slider GameObject

        if (healthSlider != null)
        {
            slider = healthSlider.GetComponent<Slider>(); // Get the Slider component from the health slider

            if (slider != null)
            {
                slider.maxValue = health; // Set the maximum value of the health slider
                slider.value = currentHealth; // Set the initial value of the health slider
            }
            else
            {
                Debug.LogError("Slider component not found on the healthSlider object.");
            }
        }
        else
        {
            Debug.LogError("HealthSlider object not found with the 'HealthEnemyBar' tag.");
        }
    }

    void Update()
    {
        // Update the slider value directly in the Update method
        slider.value = currentHealth;
    }

    public void TakeDamage(float dmg)
    {
        currentHealth -= dmg;
        Debug.Log("Enemy Health: " + currentHealth);
        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            GetComponent<LootBag>().InstantiateLoot(transform.position);
        }
    }
}
