using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class swordAttack : MonoBehaviour
{
    [SerializeField] public float SwordDamage;
    [SerializeField] public float PlayerAttackDam;
    [SerializeField] private float cooldown;
    // Start is called before the first frame update
    void Start()
    {
        //cooldown = gameObject.GetComponentInParent<GameObject>().GetComponentInParent<Player>().attackRate;
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            //Debug.Log("Enemy attacked");
            Enemy_Stats Enemy_Stats = other.gameObject.GetComponent<Enemy_Stats>();
            Enemy_Stats.TakeDamage(SwordDamage+PlayerAttackDam);
            SwordCoolingDown();
        }
        else if (other.gameObject.tag == "Boss")
        {
            Debug.Log("Boss attacked");
            other.gameObject.GetComponent<Player>().TakeDamage(SwordDamage+PlayerAttackDam);
            SwordCoolingDown();
        }
    }

    private IEnumerator SwordCoolingDown(){
        gameObject.SetActive(false);
        yield return new WaitForSeconds(cooldown);
        gameObject.SetActive(true);
    }    
}

