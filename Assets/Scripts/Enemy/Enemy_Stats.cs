using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Stats : MonoBehaviour
{
    [SerializeField] public float health = 5f;
    [SerializeField] public float attack = 2f;
    [SerializeField] public float speed = 2f;
    [SerializeField] public float attackRange = 1f;
    [SerializeField] public float attackRate = 1f;
    public void TakeDamage(float dmg)
    {
        health -= dmg;
        Debug.Log("Enemy Health: " + health);
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}
