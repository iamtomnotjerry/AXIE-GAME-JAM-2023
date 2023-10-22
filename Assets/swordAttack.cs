using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class swordAttack : MonoBehaviour
{
    [SerializeField] private float SwordDamage;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            Debug.Log("Enemy attacked");
            Enemy_SlimeAttack Enemy_SlimeAttack = other.gameObject.GetComponent<Enemy_SlimeAttack>();
            Enemy_SlimeAttack.TakeDamage(SwordDamage);
        }
    }
}
