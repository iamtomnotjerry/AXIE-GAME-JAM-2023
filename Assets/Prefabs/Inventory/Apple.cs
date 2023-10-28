using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Apple", menuName ="Items/Food", order = 1)]
public class Apple : Item, IUsable
{
    [SerializeField] private float healthToAdd;
    public void Use()
    {
        Remove();
        //insert add HP code here, use Player.MyInstance.UpdateHealth
        //or .TakeDamage with negative value? or .currenthealth +=
        Player player = GameObject.FindWithTag("Player").GetComponent<Player>();
        float finalHealthToAdd = healthToAdd + player.maxHealth * .005f + (player.maxHealth - player.currentHealth) * .1f;
        player.UpdateHealth(finalHealthToAdd);
        Debug.Log("Add health");
    }
}
