using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class RealisticTree : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = FindFirstObjectByType<Player>();
            player.GetComponent<SortingGroup>().sortingLayerName = "Background";
            player.GetComponent<SortingGroup>().sortingOrder = 9;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = FindFirstObjectByType<Player>();
            player.GetComponent<SortingGroup>().sortingLayerName = "Default";
            player.GetComponent<SortingGroup>().sortingOrder = 0;
        }
    }
}
