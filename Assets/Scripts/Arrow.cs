using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    [HideInInspector] public float ArrowVelocity = 100f;
    [SerializeField] private Rigidbody2D rb;

    [HideInInspector] public float ArrowDamage;

    private void Start()
    {
        Destroy(gameObject, 4f);
    }

    private void FixedUpdate()
    {
        rb.velocity = transform.up * 75f;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        // if (other.gameObject.tag == "Enemy"){
            Debug.Log("Enemy attacked");
        //     EnemyMovement EnemyMovement = other.gameObject.GetComponent<EnemyMovement>();
        //     EnemyMovement.TakeDamage(ArrowDamage);
        // }
        // Destroy(gameObject);
    }
}
