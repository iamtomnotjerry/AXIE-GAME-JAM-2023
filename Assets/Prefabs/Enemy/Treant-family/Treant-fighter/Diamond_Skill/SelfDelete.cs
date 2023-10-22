using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDelete : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    // Start is called before the first frame update
    private void delete(){
        Destroy(gameObject);
    }
    private void deleteParent(){
        Destroy(parent.gameObject);
    }
}