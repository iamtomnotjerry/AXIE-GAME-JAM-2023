using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelfDelete : MonoBehaviour
{
    // Start is called before the first frame update
    private void delete(){
        Destroy(gameObject);
    }
}
