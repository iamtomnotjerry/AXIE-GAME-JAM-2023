using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SmileAttackNormal : MonoBehaviour
{
    [SerializeField] private float attackDamage = 5f;
    [SerializeField] private float attackSpeed = 1f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<Player>().UpdateHealth(-attackDamage);
        }
    }
}
