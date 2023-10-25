using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ParticleDamage : MonoBehaviour
{
    private Enemy_Stats enemy_Stats;
    // Start is called before the first frame update
    void Start()
    {
        enemy_Stats = GetComponentInParent<Enemy_Stats>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnParticleCollision(GameObject other){
        if (other.tag == "Player"){
            Player playerTakeDmg;
            playerTakeDmg = other.GetComponent<Player>();
            playerTakeDmg.ParticleDamage(enemy_Stats.attack);
        }
    }
}
