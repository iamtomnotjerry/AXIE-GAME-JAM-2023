using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawnerEnemyScript : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefabs;
    [SerializeField] private float spawnRate = 2;
    [SerializeField] private float timer = 0;

    [SerializeField] private float numberSpawn;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (numberSpawn < 3)
        {
            if (timer < spawnRate)
            {
                timer = timer + Time.deltaTime;
            }
            else
            {
                Vector3 spawnPosition = transform.position; // Use the spawner's position
                Quaternion spawnRotation = Quaternion.identity; // No rotation
                Instantiate(enemyPrefabs, spawnPosition, spawnRotation);
                timer = 0;
                numberSpawn += 1;

            }
        }
        

    }
}
