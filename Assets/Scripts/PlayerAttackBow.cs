using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackBow : MonoBehaviour
{
    // [SerializeField] private AudioSource AttackEffect;
    [SerializeField] GameObject ArrowPrefab;
    [SerializeField] SpriteRenderer ArrowGFX;
    // [SerializeField] Slider BowPowerSlider;
    [SerializeField] Transform Bow;

    [Range(0, 10)]
    [SerializeField] float MaxBowCharge;
    [Range(0, 10)]
    [SerializeField] float BowPower;
    float BowCharge;
    bool IsCharging = false;

    private void Start()
    {
        // BowPowerSlider.value = 0f;
        // BowPowerSlider.maxValue = MaxBowCharge;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !IsCharging)
        {
            StartChargingBow();
        }
        else if (Input.GetMouseButtonUp(0) && IsCharging)
        {
            FireBow();
            // AttackEffect.Play();
        }
        else if (IsCharging)
        {
            ChargeBow();
        }
        else
        {
            // Handle other states or reset BowCharge as needed
        }
    }

    void StartChargingBow()
    {
        IsCharging = true;
        ArrowGFX.enabled = true;
        BowCharge = 0f;
    }

    void ChargeBow()
    {
        BowCharge += Time.deltaTime;
        // BowPowerSlider.value = BowCharge;
        if (BowCharge >= MaxBowCharge)
        {
            BowCharge = MaxBowCharge;
        }
    }

    void FireBow()
    {
        IsCharging = false;
        ArrowGFX.enabled = false;

        float ArrowSpeed = BowCharge + BowPower;
        float ArrowDamage = BowCharge * BowPower;
        //Debug.Log(BowCharge);
        float angle = Utility.AngleTowardsMouse(Bow.position); // Make sure this function exists
        Quaternion rot = Quaternion.Euler(new Vector3(0f, 0f, angle - 90f));
        GameObject arrowObject = Instantiate(ArrowPrefab, Bow.position, rot);

        if (arrowObject != null)
        {
            Arrow arrow = arrowObject.GetComponent<Arrow>();
            if (arrow != null)
            {
                arrow.ArrowVelocity = ArrowSpeed;
                arrow.ArrowDamage =ArrowDamage;
            }
            else
            {
                Debug.LogError("Arrow component not found on the instantiated arrow.");
            }
        }
        else
        {
            Debug.LogError("ArrowPrefab is not assigned or missing.");
        }
    }
}