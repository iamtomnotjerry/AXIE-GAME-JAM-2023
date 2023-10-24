using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using UnityEngine.Scripting.APIUpdating;

public class Player : MonoBehaviour
{
    // Serialized fields for inspector visibility
    [SerializeField] private GameObject hand;            // Reference to the hand GameObject

    //Player health header
    //
    //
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
    //Player attack damage header
    //
    //
    [Header("Player Attack Damge")]
    [SerializeField] private float attack = 10f;        // Attack power
    [SerializeField] private float speed = 10f;         // Movement speed
    [SerializeField] private float defence = 10f;       // Defense power
    [SerializeField] private Rigidbody2D rigidBody2D;   // Rigidbody component for physics
    [SerializeField] private SkeletonAnimation skeletonAnimation; // Spine animation component
    [SerializeField] private GameObject healthSlider;    // Reference to the health slider GameObject
    private Slider slider;       // The health slider
    private float current = -1;  // Used to track the player's current movement direction
    private bool enableRotateHand = true; // Flag to enable/disable hand rotation

    private void Awake()
    {
        healthSlider = GameObject.FindGameObjectWithTag("HealthBar"); // Find the health slider GameObject
    }
    private void Start()
    {
        currentHealth = maxHealth;  // Initialize health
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
    private void Move()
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

        if (Input.GetKeyDown(KeyCode.Space))
        {
            TakeDamage(20); // Inflict damage to the player
        }
        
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
            Debug.Log("Player respawn");
        }
    }

    private void OnGUI()
    {
        float t = Time.deltaTime / 1f;
        slider.value = Mathf.Lerp(slider.value, currentHealth, t); // Smoothly update the health slider value
    }

    private void TakeDamage(int damage)
    {
        currentHealth -= damage; // Apply damage to the player
        Debug.Log(currentHealth); // Log the current health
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
        }
    }
    private void OnTriggerEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("EnemyAttack"))
        {
            float dmgTaken = other.GetComponentInParent<Enemy_Stats>().attack;
            TakeDamage(dmgTaken);
        }
    }

    private void RotateHand()
    {
        float angle = Utility.AngleTowardsMouse(hand.transform.position); // Calculate angle towards the mouse cursor
        angle -= 180f; // Adjust angle
        hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle)); // Apply the calculated rotation to the hand
    }

}
