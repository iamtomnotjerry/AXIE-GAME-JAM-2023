using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerEnemyScript : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefabs;
    [SerializeField] private float numberSpawn;
    void Update()
    {
        if (numberSpawn > 0)
        {
                Vector3 spawnPosition = transform.position; // Use the spawner's position
                Quaternion spawnRotation = Quaternion.identity; // No rotation
                Instantiate(enemyPrefabs, spawnPosition, spawnRotation);
                numberSpawn -= 1;
            }
        }
}
