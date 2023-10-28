using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] GameObject playerPosition;
  
    // Update is called once per frame
    private void Update()
    {
        if (playerPosition == null){
            playerPosition = GameObject.FindGameObjectWithTag("Player");
        }
        if (playerPosition.transform.position.x <= 26.5f && playerPosition.transform.position.x >= -26f)
        {
            transform.position = new Vector3(playerPosition.transform.position.x, transform.position.y, -10);
        }
        if (playerPosition.transform.position.y <= 22.5f && playerPosition.transform.position.y >= -22.5f)
        {
            transform.position = new Vector3(transform.position.x, playerPosition.transform.position.y, -10);
        }
    }
}
