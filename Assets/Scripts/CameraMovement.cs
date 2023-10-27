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
        if (playerPosition.transform.position.x <= 1 && playerPosition.transform.position.x >= -20){
            transform.position = new Vector3(playerPosition.transform.position.x, 0, -10);
        }
    }
}
