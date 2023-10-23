using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using Unity.VisualScripting;
using TMPro;

public class Player : MonoBehaviour
{    
    [Header("Player Movement")]
    [SerializeField] private Rigidbody2D rigidBody2D;   // Rigidbody component for physics
    [SerializeField] private SkeletonAnimation skeletonAnimation; // Spine animation component
    [SerializeField] private float speed = 10f;         // Movement speed
    private float current = -1;  // Used to track the player's current movement direction
    private void Move() // Player movement
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontalMove = horizontal * speed;
        float verticalMove = vertical * speed * 0.6f;
        rigidBody2D.velocity = new Vector2(horizontalMove, verticalMove); // Apply movement to the player
        if (horizontal != 0 || vertical != 0)
        {
            skeletonAnimation.AnimationName = "action/run"; // Play run animation
            skeletonAnimation.timeScale = (horizontal == 0) ? 3.5f : 2.5f; // Adjust animation speed
        }
        else
        {
            skeletonAnimation.AnimationName = "action/idle/normal"; // Play idle animation
            skeletonAnimation.timeScale = 1;
        }

        if (horizontal != current && horizontal != 0)
        {
            transform.Rotate(new Vector3(0, 180, 0)); // Rotate the player's model based on movement direction
            current = horizontal;
        }
    }
    [Header("Player Health")]
    [SerializeField] private GameObject healthSlider;    // Reference to the health slider GameObject
    private Slider slider;// The health slider
    [SerializeField] private float currentHealth = 0f;  // Current health of the player
    [SerializeField] private float maxHealth = 100f;    // Maximum health of the player
    
    private void OnGUI()
    {
        float t = Time.deltaTime / 1f;
        slider.value = Mathf.Lerp(slider.value, currentHealth, t); // Smoothly update the health slider value
    }
    public void UpdateHealth(float mod)
    {
        currentHealth += mod; // Update player's health
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth; // Ensure health doesn't exceed the maximum
        }
        else if (currentHealth <= 0)
        {
            currentHealth = 0f; // Player's health reached zero, perform respawn logic
        }
    }
    private void TakeDamage(float damage)
    {
        damage = damage - defence;
        currentHealth -= damage; // Apply damage to the player
        Debug.Log(currentHealth);
    }
    public void ParticleDamage(float damage)
    {
        TakeDamage(damage);
    }
    [Header("Player Attack Damge")]
    [SerializeField] private float attack = 10f;        // Attack power

    [Header("Player Defence")]
    [SerializeField] private float defence = 10f;       // Defense power

    [Header("Player EXP")]
    [SerializeField] private GameObject level;
    [SerializeField] private GameObject ExpSlider;    // Reference to the health slider GameObject
    private Slider sliderExp;// The health slider
    private TMP_Text levelText;
    [SerializeField] private float currentExperience;
    [SerializeField] private float maxExperience;
    [SerializeField] private float currentLevel;
    private void OnEnable()
    {
        ExperienceManager.Instance.OnExperienceChance += HandleExperienceChange;
    }
    private void OnDisable()
    {
        ExperienceManager.Instance.OnExperienceChance -= HandleExperienceChange;
    }
    private void HandleExperienceChange(float newExperience)
    {
        currentExperience += newExperience;
        if (currentExperience >= maxExperience)
        {
            levelUp();
        }
        if (sliderExp != null)
        {
            sliderExp.value = currentExperience;
            sliderExp.maxValue = maxExperience;
        }
        if (levelText != null)
        {
            levelText.text = "Level " + currentLevel.ToString();
        }
    }
    private void levelUp()
    {
        maxHealth += 10;
        currentHealth = maxHealth;
        currentLevel++;
        currentExperience = 0;
        maxExperience = CalculateMaxExperience(currentLevel + 1);
        if (slider != null)
        {
            slider.maxValue = maxHealth;
        }
    }
    private float CalculateMaxExperience(float level)
    {
        // Use a linear progression for maxExperience
        // You can adjust the multiplier as needed for your game's balance
        float baseExperience = 100; // You can adjust this value
        float experiencePerLevel = 50; // You can adjust this value

        return baseExperience + (level - 1) * experiencePerLevel;
    }

    [Header("Player hand")]
    [SerializeField] private GameObject hand;            // Reference to the hand GameObject
    private bool enableRotateHand = true; // Flag to enable/disable hand rotation
    private void RotateHand()
    {
        float angle = Utility.AngleTowardsMouse(hand.transform.position); // Calculate angle towards the mouse cursor
        angle -= 180f; // Adjust angle
        hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle)); // Apply the calculated rotation to the hand
    }
    private void Start()
    {
        currentHealth = maxHealth;  // Initialize health
        healthSlider = GameObject.FindGameObjectWithTag("HealthBar"); // Find the health slider GameObject
        ExpSlider = GameObject.FindGameObjectWithTag("ExpBar");
        level = GameObject.FindGameObjectWithTag("LevelText");
        sliderExp = ExpSlider.GetComponent<Slider>();
        sliderExp.maxValue = maxExperience;
        levelText = level.GetComponent<TMP_Text>();

        if (healthSlider != null)
        {
            slider = healthSlider.GetComponent<Slider>(); // Get the Slider component from the health slider

            if (slider != null)
            {
                slider.maxValue = maxHealth; // Set the maximum value of the health slider
            }
            else
            {
                Debug.LogError("Slider component not found on the healthSlider object.");
            }
        }
        else
        {
            Debug.LogError("HealthSlider object not found with the 'HealthBar' tag.");
        }
    }

    private void Update()
    {
        if (enableRotateHand)
        {
            RotateHand(); // Rotate the hand towards the mouse cursor
        }
        Move();
    }
    private void OnCollisionEnter2D(Collision2D item)
    {
        if (item.gameObject.CompareTag("itemBow"))
        {
            enableRotateHand = false; // Disable hand rotation temporarily
            hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
            item.gameObject.transform.SetParent(hand.transform); // Attach the collected item to the hand
            item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.01f, hand.transform.position.y - 0.02f); // Position the collected item
            enableRotateHand = true; // Re-enable hand rotation
            item.gameObject.GetComponent<PlayerAttackBow>().enabled = true;
        }
        if (item.gameObject.CompareTag("itemSword"))
        {
            enableRotateHand = false; // Disable hand rotation temporarily
            hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
            item.gameObject.transform.SetParent(hand.transform); // Attach the collected item to the hand
            item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.5f, hand.transform.position.y - 0.02f); // Position the collected item
            enableRotateHand = true; // Re-enable hand rotation
            item.gameObject.GetComponent<swordAttack>().PlayerAttackDam = attack;

        }
            
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemyAttack"))
        {
            float dmgTaken = other.GetComponentInParent<Enemy_Stats>().attack;
            TakeDamage(dmgTaken);
        }
    }
}
