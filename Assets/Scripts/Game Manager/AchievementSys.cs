using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

public class AchievementSys : MonoBehaviour
{
    [SerializeField] private int playerCPS = 1;
    private int counter = 0;
    private float timer = 0;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Achievement Unlocked: Thank you!"); //Enter Achi Thank You here, after the loading screen, only toggle once.
    }

    // Update is called once per frame
    void Update()
    {
        CPS();
    }
    
    void CPS()  //Calculate CPS of player
    {
        timer += Time.deltaTime;
        if (Input.GetMouseButtonDown(0))
        {
            counter++;
        }
        if (timer >= 1)
        {
            timer = 0;
            if (counter >= playerCPS)
            {
                Debug.Log("Achievement Unlocked" + " The Mouse Molester"); //Enter Achi Mouse Molester here
            }
            counter = 0;
        }
    }


}
