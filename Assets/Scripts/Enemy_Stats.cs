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
    // Start is called before the first frame update
    void Start()
    {
        //none
    }

    // Update is called once per frame
    void Update()
    {
        //none
    }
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
