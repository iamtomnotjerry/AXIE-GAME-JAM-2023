using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonBullet : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    [SerializeField] private float atkRate;
    private float cooldown;
    private void Start(){
        cooldown = atkRate;
    }
    private void Update(){
        if (cooldown >= 0f){
            cooldown -= Time.deltaTime;
        } else {
            Instantiate(bullet,transform.position,transform.rotation);
            cooldown = atkRate;
        }
    }
}
