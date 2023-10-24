using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XEntity.InventoryItemSystem;

public class SpawnerPlayerScript : MonoBehaviour
{
    public List<GameObject> playerPrefabs; // List of player prefabs

    public bool playerSpawned = false;
    // [SerializeField] private GameObject container;

    // Start is called before the first frame update
    void Start()
    {
        if (playerPrefabs.Count > 0)
        {
            // Choose a random index from the list
            int randomIndex = Random.Range(0, playerPrefabs.Count);

            // Specify the position and rotation for the instantiation
            Vector3 spawnPosition = transform.position; // Use the spawner's position
            Quaternion spawnRotation = Quaternion.identity; // No rotation

            // Instantiate the player prefab at the specified position and rotation
            Instantiate(playerPrefabs[randomIndex], spawnPosition, spawnRotation);
            playerSpawned = true;
            // container.GetComponent<ItemContainer>().GetInteractor();
        }
        else
        {
            Debug.LogError("No player prefabs assigned to the list.");
        }
    }
}
