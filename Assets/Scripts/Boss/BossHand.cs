using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossHand : MonoBehaviour
{
    public float rotationSpeed = 60.0f; // Adjust the rotation speed as needed

    [SerializeField] private GameObject hand;
    // Start is called before the first frame update
    void Start()
    {
        hand = transform.GetChild(0).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        RotateHand();
    }
    private void RotateHand()
    {
        hand.transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime * 2);
    }
}
