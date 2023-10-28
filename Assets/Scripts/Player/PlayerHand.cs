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
    //Child objects of hand
    private GameObject hand1; // carry sword
    private GameObject hand2; // carry bow
    private bool enableRotateHand = true; // Flag to enable/disable hand rotation
    private void RotateHand()
    {
        float angle = Utility.AngleTowardsMouse(hand.transform.position); // Calculate angle towards the mouse cursor
        angle -= 180f; // Adjust angle
        hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, angle)); // Apply the calculated rotation to the hand
    }

    private void SwitchHand(){
        if (!hand.transform.GetChild(0).GetComponent<SwordCoroutine>().HandUnswitchable){
            if (Input.GetKeyDown("1")){
                hand1.SetActive(true);
                hand2.SetActive(false);
            }
            if (Input.GetKeyDown("2")){
                hand1.SetActive(false);
                hand2.SetActive(true);
            }
        }
    }
    //Compare grade of weapon, if sword call (,0), bow call (,1)
    private bool CompareGrade(GameObject item ,int n){
        if (item.GetComponent<ItemGrade>().grade > hand.transform.GetChild(n).transform.GetChild(0).gameObject.GetComponent<ItemGrade>().grade){
            return true;
        }
        return false;
    }
    // Start is called before the first frame update
    void Start()
    {
        Player = GetComponent<Player>();
        PlayerAttack = Player.attack;
        hand1 = hand.transform.GetChild(0).gameObject;
        hand2 = hand.transform.GetChild(1).gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (enableRotateHand)
        {
            RotateHand(); // Rotate the hand towards the mouse cursor
        }
        SwitchHand();
    }
    private void OnTriggerEnter2D(Collider2D item)
    {
        if (item.gameObject.CompareTag("itemBow"))
        {
            if (CompareGrade(item.gameObject,1)){
                Destroy(hand2.transform.GetChild(0).gameObject);
                enableRotateHand = false; // Disable hand rotation temporarily
                hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
                item.gameObject.transform.SetParent(hand2.transform); // Attach the collected item to the hand 2 that hold bow
                item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.01f, hand.transform.position.y - 0.02f); // Position the collected item
                enableRotateHand = true; // Re-enable hand rotation
                item.gameObject.GetComponent<PlayerAttackBow>().enabled = true;
                Debug.Log("Bow picked up");
            } else {
                Destroy(item.gameObject);
            }
        }
        if (item.gameObject.CompareTag("itemSword"))
        {
            if (CompareGrade(item.gameObject,0)){
                Destroy(hand1.transform.GetChild(0).gameObject);
                enableRotateHand = false; // Disable hand rotation temporarily
                hand.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, 0f)); // Reset hand rotation
                item.gameObject.transform.SetParent(hand1.transform); // Attach the collected item to the hand 1 that hold sword
                item.gameObject.transform.position = new Vector2(hand.transform.position.x - 1.5f, hand.transform.position.y - 0.02f); // Position the collected item
                enableRotateHand = true; // Re-enable hand rotation
                item.gameObject.GetComponent<swordAttack>().PlayerAttackDam = PlayerAttack;
                Debug.Log("Sword picked up");
            } else {
                Destroy(item.gameObject);
            }
        }
    }
}
