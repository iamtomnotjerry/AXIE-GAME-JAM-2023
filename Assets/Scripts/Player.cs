using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private float currentHealth = 0f;
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float Attack = 10f;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float Defence = 10f;
    [SerializeField] private Rigidbody2D Rigidbody2D;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    [SerializeField] private Slider healthSlider;
    float current = -1;
    private void Start()
    {
        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
    }
    private void Update()
    {

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontalMove = horizontal * Speed;
        float verticalMove = vertical * Speed * 0.6f;
        Rigidbody2D.velocity = new Vector2(horizontalMove, verticalMove);
        if (horizontal != 0 || vertical != 0)
        {
            SkeletonAnimation.AnimationName = "action/run";
            SkeletonAnimation.timeScale = (horizontal == 0) ? 3.5f : 2.5f;

        }
        else
        {
            SkeletonAnimation.AnimationName = "action/idle/normal";
            SkeletonAnimation.timeScale = 1;
        }
        if (horizontal != current && horizontal != 0)
        {
            transform.Rotate(new Vector3(0, 180, 0));
            current = horizontal;
        }
        if (Input.GetKeyDown(KeyCode.Space)){
            TakeDamage(20);
        }
    }
    public void UpdateHealth(float mod)
    {
        currentHealth += mod;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        else if (currentHealth <= 0)
        {
            currentHealth = 0f;
            Debug.Log("player respawn");
        }
    }
    private void OnGUI()
    {
        float t = Time.deltaTime / 1f;
        healthSlider.value = Mathf.Lerp(healthSlider.value, currentHealth, t);
    }
    private void TakeDamage(int damage){
        currentHealth -= damage;
        Debug.Log(currentHealth);
    }

    private void OnCollisionEnter2D(Collision2D item) 
    {
        if (item.)
        
    }
}
