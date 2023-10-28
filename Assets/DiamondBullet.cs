using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondBullet : MonoBehaviour
{
    [HideInInspector] public float BulletVelocity = 15f;
    [SerializeField] private Rigidbody2D rb;

    public float Damage;

    private void Start()
    {
        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        rb.velocity = transform.up * BulletVelocity;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player"){
            other.gameObject.GetComponent<Player>().TakeDamage(Damage);
        }
        Destroy(gameObject);
    }
}
