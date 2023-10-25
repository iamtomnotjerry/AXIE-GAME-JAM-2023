using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDelete : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    // Start is called before the first frame update
    public void delete(){
        Destroy(gameObject);
    }
    public void deleteParent(){
        Destroy(parent.gameObject);
    }
}