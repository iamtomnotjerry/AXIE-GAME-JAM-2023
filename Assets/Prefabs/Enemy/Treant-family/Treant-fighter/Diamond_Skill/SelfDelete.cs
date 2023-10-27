using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDelete : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    public void delete(){
        Destroy(gameObject);
    }
    public void deleteParent()
    {
            Destroy(parent.gameObject);
    }
}