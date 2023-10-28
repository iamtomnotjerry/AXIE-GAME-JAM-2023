using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class swordAttack : MonoBehaviour
{
    // The damage inflicted by the sword (publicly accessible).
    [SerializeField] public float SwordDamage;
    // Additional player attack damage (publicly accessible).
    [SerializeField] public float PlayerAttackDam;
    [SerializeField] public float swordCooldown = 1f;
    [SerializeField] private ParticleSystem HitEffect;

    void OnTriggerEnter2D(Collider2D other){
        if (other.CompareTag("Enemy") || other.CompareTag("Boss")){
            Debug.Log("Particle here");
            Instantiate(HitEffect,new Vector2(transform.position.x, transform.position.y), transform.rotation);
            GetComponentInParent<SwordCoroutine>().StartSwordCooldown(swordCooldown);
        }
    }

}