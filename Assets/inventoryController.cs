using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class inventoryController : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject hpSlider;
    [SerializeField] private Sprite sword;
    [SerializeField] private Image IconImg;
    private bool isOpen = false;
    private void Update()
    {
        if (!isOpen) OpenInv();
        else CloseInv();
    }
    void OpenInv()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            inventory.SetActive(true); // turn on inventory
            hpSlider.SetActive(false); //turn off inventory
            Time.timeScale = 0; //stop game
            isOpen = true;
        }
    }
    void CloseInv()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Time.timeScale = 1; //resume game
            inventory.SetActive(false);
            hpSlider.SetActive(true);
            isOpen = false;
        }
    }
    public void Next() //write this as a scalable method!
    {
        IconImg.overrideSprite = sword;
        //possible solution
        //call put Dictionary keys in a list then use a counter var called "i" for ex.
        //for each i, we call the corresponding Dictionary Key.
    }
}
