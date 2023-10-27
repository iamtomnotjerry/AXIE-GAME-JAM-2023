using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReminderShopping : MonoBehaviour
{
    private bool oneTime = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (EnemyCleared() && oneTime)
        {
            Debug.Log("A");
            oneTime = false;
        }
    }

    private bool EnemyCleared()
    {
        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null) return true;
        return false;
    }

}
