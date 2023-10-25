using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Apple", menuName ="Items/Food", order = 1)]
public class Apple : Item, IUsable
{
    [SerializeField] private int healthToAdd;
    public void Use()
    {
        Remove();
        //insert add HP code here, use Player.MyInstance.UpdateHealth
        //or .TakeDamage with negative value? or .currenthealth +=
        Debug.Log("Add health");
    }
}
