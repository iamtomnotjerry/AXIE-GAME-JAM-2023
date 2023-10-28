using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    [HideInInspector] public float ArrowVelocity = 100f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private ParticleSystem HitEffect;

    public float ArrowDamage;

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void FixedUpdate()
    {
        rb.velocity = transform.up * 75f;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy"){
            Debug.Log("Enemy attacked");
            Enemy_Stats Enemy_Stats = other.gameObject.GetComponent<Enemy_Stats>();
            Instantiate(HitEffect,new Vector2(transform.position.x, transform.position.y), transform.rotation);
            Enemy_Stats.TakeDamage(ArrowDamage);
        }
        Destroy(gameObject);
    }
}
