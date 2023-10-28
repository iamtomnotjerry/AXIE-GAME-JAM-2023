using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordCoroutine : MonoBehaviour
{
    public bool HandUnswitchable = false;
    public void StartSwordCooldown(float second){
        StartCoroutine(SwordCooldown(second));
    }
    private IEnumerator SwordCooldown(float second){
        float _second = second; //Nevermind this, just poorly coded
        GameObject sword = transform.GetChild(0).gameObject;
        HandUnswitchable = true;
        sword.SetActive(false);
        yield return new WaitForSeconds(_second);
        HandUnswitchable = false;
        sword.SetActive(true);
    }
}
