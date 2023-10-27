using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerEnemyScript : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefabs;
    [SerializeField] private float numberSpawn;
    public void SpawnEnemy()
    {
        Vector3 spawnPosition = transform.position; // Use the spawner's position
        Quaternion spawnRotation = Quaternion.identity; // No rotation
        Instantiate(enemyPrefabs, spawnPosition, spawnRotation);
    }
}
