using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEditor;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float Health = 100f;
    [SerializeField] private float Attack = 10f;
    [SerializeField] private float Speed = 5f;
    [SerializeField] private float Defence = 10f;
    [SerializeField] private Rigidbody2D Rigidbody2D;
    [SerializeField] private SkeletonAnimation SkeletonAnimation;
    float current = -1;
    private void Update()
    {

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        float horizontalMove = horizontal * Speed;
        float verticalMove = vertical * Speed * 0.6f;
        Rigidbody2D.velocity = new Vector2(horizontalMove, verticalMove);
        if (horizontal != 0 || vertical != 0)
        {
            SkeletonAnimation.AnimationName = "action/run";
            SkeletonAnimation.timeScale = (horizontal == 0) ? 3.5f : 2.5f;

        }
        else
        {
            SkeletonAnimation.AnimationName = "action/idle/normal";
            SkeletonAnimation.timeScale = 1;
        }
        if (horizontal != current && horizontal != 0)
        {
            transform.Rotate(new Vector3(0, 180, 0));
            current = horizontal;
        }
    }
}
