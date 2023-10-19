using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerPlayerScript : MonoBehaviour
{
    public GameObject spawnerPlayer;
    // Start is called before the first frame update
    void Start()
    {
        Instantiate(spawnerPlayer);
    }

}
