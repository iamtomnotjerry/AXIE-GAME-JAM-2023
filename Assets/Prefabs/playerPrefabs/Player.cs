using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using Unity.VisualScripting;
using TMPro;

public class Player : MonoBehaviour
{
    //Singleton
    private static Player instance;
    public static Player MyInstance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<Player>();
            }
            return instance;
        }
    }


    [Header("Player Health")]
    [SerializeField] private GameObject healthSlider;    // Reference to the health slider GameObject
    private Slider slider;// The health slider
    [SerializeField] public float currentHealth = 0f;  // Current health of the player
    [SerializeField] public float maxHealth = 100f;    // Maximum health of the player
    public float attackRate = 2f;
    public float cooldown = 0;
    private void OnGUI()
    {
        if (gameObject.tag != "Player") return;
        float t = Time.deltaTime / 1f;
        slider.value = Mathf.Lerp(slider.value, currentHealth, t); // Smoothly update the health slider value
    }
    public void UpdateHealth(float mod)
    {
        currentHealth += mod; // Update player's health
    }
    public void TakeDamage(float damage)
    {
        damage = damage * (1 - (defence / 100));
        currentHealth -= damage; // Apply damage to the player
        Instantiate(takeDamageFx, transform);
        //Take damage effect
    }
    private bool isDead;
    public GameObject gameOverUI;
    void Update()
    {
        if (currentHealth < 0 && !isDead)
        {
            gameOverUI.SetActive(true);
            isDead = true;
            Destroy(gameObject);
        }
    }
    public void ParticleDamage(float damage)
    {
        TakeDamage(damage);
    }
    [Header("Player Attack Damge")]
    [SerializeField] public float attack = 10f;        // Attack power

    [Header("Player Defence")]
    [SerializeField] public float defence = 10f;       // Defense power

    [Header("Player EXP")]
    [SerializeField] private GameObject level;
    [SerializeField] private GameObject ExpSlider;    // Reference to the health slider GameObject
    private Slider sliderExp;// The health slider
    private TMP_Text levelText;
    [SerializeField] private float currentExperience;
    [SerializeField] private float maxExperience;
    [SerializeField] private float currentLevel;
    [Header("Other")]
    [SerializeField] private ParticleSystem takeDamageFx;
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
    private float addHealth;
    private void levelUp()
    {
        attack += attack * 0.1f;
        defence += defence * 0.1f;
        addHealth = maxHealth * 0.1f;
        maxHealth += addHealth;
        currentHealth += addHealth;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth; // Ensure health doesn't exceed the maximum
        }
        currentLevel++;
        currentExperience = 0;
        FindFirstObjectByType<openInventory>().PushStats();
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


    private void Start()
    {
        gameOverUI = GameObject.FindGameObjectWithTag("GameOverScreen").transform.GetChild(0).gameObject;
        currentHealth = maxHealth;  // Initialize health
        healthSlider = transform.GetChild(1).GetChild(0).gameObject; // Find the health slider GameObject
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
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("EnemyAttack"))
        {
            float dmgTaken = other.GetComponentInParent<Enemy_Stats>().attack;
            TakeDamage(dmgTaken);
        }
        if (other.gameObject.CompareTag("BossAttack"))
        {
            Debug.Log("taken dmg from boss");
            float BossDmg = GameObject.FindGameObjectWithTag("Boss").GetComponent<Boss>().attack;
            float dmgTaken = other.gameObject.GetComponent<swordAttack>().SwordDamage + BossDmg;
            TakeDamage(dmgTaken);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            float BossDmgCollision = other.gameObject.GetComponent<Enemy_Stats>().attack;
            TakeDamage(BossDmgCollision);
        }
    }
}

