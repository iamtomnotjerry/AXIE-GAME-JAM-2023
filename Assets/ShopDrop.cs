using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopDrop : MonoBehaviour
{

    public GameObject weaponSpawner;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void SpawnWeapon()
    {
        Instantiate(weaponSpawner,new Vector3(-28f,-0.75f,-3.5f),weaponSpawner.transform.rotation);
    }
}
