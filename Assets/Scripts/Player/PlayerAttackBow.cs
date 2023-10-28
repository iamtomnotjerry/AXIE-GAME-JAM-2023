using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAttackBow : MonoBehaviour
{
    // [SerializeField] private AudioSource AttackEffect;
    [SerializeField] GameObject ArrowPrefab;
    [SerializeField] SpriteRenderer ArrowGFX;
    // [SerializeField] Slider BowPowerSlider;
    [SerializeField] Transform Bow;
    [SerializeField] private List<ParticleSystem> bowChargeFx = new List<ParticleSystem>();

    [Range(0, 10)]
    [SerializeField] float MaxBowCharge;
    [Range(0, 10)]
    [SerializeField] float BowPower;
    float BowCharge;
    bool IsCharging = false;
    int chargeStage = 0;

    private void Start()
    {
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
        if (transform.parent == null) { return; }
        IsCharging = true;
        ArrowGFX.enabled = true;
        BowCharge = 0f;
        chargeStage = 0;
    }

    void ChargeBow()
    {
        BowCharge += Time.deltaTime;
        // BowPowerSlider.value = BowCharge;
        if (BowCharge >= MaxBowCharge)
        {
            BowCharge = MaxBowCharge;
        }
        if (BowCharge >= MaxBowCharge * 0.95 && chargeStage==2){
            Destroy(transform.GetChild(1).gameObject);
            Instantiate(bowChargeFx[2], transform);
            chargeStage++;
        } else if (BowCharge >= MaxBowCharge * 0.45 && chargeStage==1){
            Destroy(transform.GetChild(1).gameObject);
            Instantiate(bowChargeFx[1], transform);
            chargeStage++;
        } else if (BowCharge >= MaxBowCharge * 0.05 && chargeStage==0){
            Instantiate(bowChargeFx[0], transform);
            chargeStage++;
        }
    }

    void FireBow()
    {
        IsCharging = false;
        ArrowGFX.enabled = false;

        if (transform.childCount == 2){
            Destroy(transform.GetChild(1).gameObject);
        }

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