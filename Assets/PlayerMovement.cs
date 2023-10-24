using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Movement")]
    [SerializeField] private Rigidbody2D rigidBody2D;   // Rigidbody component for physics
    [SerializeField] private SkeletonAnimation skeletonAnimation; // Spine animation component
    [SerializeField] private float speed = 10f;         // Movement speed
    private float current = -1;  // Used to track the player's current movement direction
    private void Move() // Player movement
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontalMove = horizontal * speed;
        float verticalMove = vertical * speed * 0.6f;
        rigidBody2D.velocity = new Vector2(horizontalMove, verticalMove); // Apply movement to the player

        if (horizontal != 0 || vertical != 0)
        {
            skeletonAnimation.AnimationName = "action/run"; // Play run animation
            skeletonAnimation.timeScale = (horizontal == 0) ? 3.5f : 2.5f; // Adjust animation speed
        }
        else
        {
            skeletonAnimation.AnimationName = "action/idle/normal"; // Play idle animation
            skeletonAnimation.timeScale = 1;
        }

        if (horizontal != current && horizontal != 0)
        {
            transform.Rotate(new Vector3(0, 180, 0)); // Rotate the player's model based on movement direction
            current = horizontal;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }
}
