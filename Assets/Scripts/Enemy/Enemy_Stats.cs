//This script essentially manages the health and damage-taking logic for an enemy in the game,
// as well as how it interacts with the player's sword attacks and handles experience points and loot drops upon its defeat.

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy_Stats : MonoBehaviour
{
    // The enemy's current health (initially set to 0).
    public GameObject EnemyDeadPrefab;
    [SerializeField] private float currentHealth = 0f;

    // The maximum health of the enemy (initially set to 5).
    [SerializeField] public float health = 5f;

    // Damage the enemy's attack inflicts (initially set to 2).
    [SerializeField] public float attack = 2f;

    // How fast the enemy moves (initially set to 2).
    [SerializeField] public float speed = 2f;

    // The range of the enemy's attack (initially set to 1).
    [SerializeField] public float attackRange = 1f;

    // The rate at which the enemy attacks (initially set to 1 attack per second).
    [SerializeField] public float attackRate = 1f;

    // Experience points awarded when the enemy is defeated (set to 20).
    [SerializeField] private float expAmount = 20;

    // A count of how many enemies have been killed (not used in this script).
    private int enemyKilled;

    // Variables to store damage from a player's sword and additional player attack damage.
    private float SwordDamage;
    private float PlayerAttackDam;

    // This method is called when the enemy is created.
    void Start()
    {
        // Initialize the enemy's current health with the maximum health.
        currentHealth = health;
    }

    // This method is called when the enemy takes damage.
    public void TakeDamage(float dmg)
    {
        // Reduce the enemy's health by the given damage amount.
        currentHealth -= dmg;

        // If the enemy's health drops to or below 0, it's destroyed.
        if (currentHealth <= 0)
        {
            Vector3 spawnPosition = transform.position; // Use the spawner's position
            Quaternion spawnRotation = Quaternion.identity; // No rotation
            Destroy(gameObject);
            GameObject enemyDeadObject = Instantiate(EnemyDeadPrefab, spawnPosition, spawnRotation);
            Destroy(enemyDeadObject, 3f);


            // Find the game manager ("GM") in the scene.
            GM gm = GameObject.FindWithTag("GameController").GetComponent<GM>();

            // If the game manager is found, increment the enemyKilled count.
            if (gm != null)
            {
                gm.enemyKilled++;
            }

            
        }
    }

    // This method is called when something enters the enemy's trigger collider.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the entering object has the "itemSword" tag.
        if (other.gameObject.CompareTag("itemSword"))
        {
            // Get the SwordDamage and PlayerAttackDam values from the entering object's swordAttack component.
            SwordDamage = other.gameObject.GetComponent<swordAttack>().SwordDamage;
            PlayerAttackDam = other.gameObject.GetComponent<swordAttack>().PlayerAttackDam;

            // Call the TakeDamage method, applying the combined damage from the sword and player's attack.
            TakeDamage(SwordDamage + PlayerAttackDam);
            // Create a loot drop at the enemy's position.
            GetComponent<LootBag>().InstantiateLoot(transform.position);
            // Add experience points to the player.
            ExperienceManager.Instance.AddExperience(expAmount);
        }
    }
    // private float canAttack;
    // [SerializeField] private float attackSpeed = 1f;
    // private void OnCollisionStay2D(Collision2D other)
    // {
    //     if (other.gameObject.tag == "Player")
    //     {
    //         if (attackSpeed <= canAttack)
    //         {
    //             other.gameObject.GetComponent<Player>().TakeDamage(attack);
    //             canAttack = 0f;
    //         }
    //         else
    //         {
    //             canAttack += Time.deltaTime;
    //         }
    //     }
    // }
}
