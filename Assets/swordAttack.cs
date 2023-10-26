using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class swordAttack : MonoBehaviour
{
    // The damage inflicted by the sword (publicly accessible).
    [SerializeField] public float SwordDamage;

    // Additional player attack damage (publicly accessible).
    [SerializeField] public float PlayerAttackDam;
}