using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;
using Unity.VisualScripting;
using TMPro;

public class PlayerHand : MonoBehaviour
{
    private float PlayerAttack;
    [SerializeField] private Player Player;

    [Header("Player hand")]
    [SerializeField] private GameObject hand;            // Reference to the hand GameObject
    private bool enableRotateHand = true; // Flag to enable/disable hand rotation
    private void RotateHand()
    {
        float angle = Utility.AngleTowardsMouse(hand.transform.position); // Calculate angle towards the mouse cursor
        angle -= 180f; // Adjust angle
        hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle)); // Apply the calculated rotation to the hand
    }
    // Start is called before the first frame update
    void Start()
    {
        Player = GetComponent<Player>();
        PlayerAttack = Player.attack;
    }

    // Update is called once per frame
    void Update()
    {
        if (enableRotateHand)
        {
            RotateHand(); // Rotate the hand towards the mouse cursor
        }
    }
    private void OnCollisionEnter2D(Collision2D item)
    {
        if (item.gameObject.CompareTag("itemBow"))
        {
            enableRotateHand = false; // Disable hand rotation temporarily
            hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
            item.gameObject.transform.SetParent(hand.transform); // Attach the collected item to the hand
            item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.01f, hand.transform.position.y - 0.02f); // Position the collected item
            enableRotateHand = true; // Re-enable hand rotation
            item.gameObject.GetComponent<PlayerAttackBow>().enabled = true;
        }
        if (item.gameObject.CompareTag("itemSword"))
        {
            enableRotateHand = false; // Disable hand rotation temporarily
            hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
            item.gameObject.transform.SetParent(hand.transform); // Attach the collected item to the hand
            item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.5f, hand.transform.position.y - 0.02f); // Position the collected item
            enableRotateHand = true; // Re-enable hand rotation
            item.gameObject.GetComponent<swordAttack>().PlayerAttackDam = PlayerAttack;

        }
    }
}
