using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] private GameObject popOutMenu;
    [SerializeField] private GameObject stick;
    [SerializeField] private GameObject gm;
    public void PopOut()
    {
        if (popOutMenu.active)
        {

            popOutMenu.SetActive(false);
        }
        else
        {

            popOutMenu.SetActive(true);
        }
    }
    //Below codes are UNSCALABLE, sorry future editor muahahahaha
    public void Full()
    {
        stick.transform.position = GameObject.FindWithTag("FullVolume").transform.position;
        gm.GetComponent<AudioSource>().volume = 1.0f;
    }

    public void Half()
    {
        stick.transform.position = GameObject.FindWithTag("HalfVolume").transform.position;
        gm.GetComponent<AudioSource>().volume = 0.5f;
    }

    public void Off()
    {
        stick.transform.position = GameObject.FindWithTag("OffVolume").transform.position;
        gm.GetComponent<AudioSource>().volume = 0f;
    }
}
