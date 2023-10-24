using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GM : MonoBehaviour
{
    public GameObject bossPrefab; // The prefab of your boss character
    private bool bossSpawned = false;
    public int enemyKilled = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bossPrefab = GameObject.FindWithTag("Player");
        if ( enemyKilled >= 18 && !bossSpawned)
        { 
            if (bossPrefab != null)
            {
                spawnBoss();
                bossSpawned = true; // Set
            }
        }
    }
    GameObject spawnBoss()
    {
        Vector3 bossSpawnPosition = transform.position; // Use the GM's position
        GameObject newBoss = Instantiate(bossPrefab, bossSpawnPosition, Quaternion.identity);
        PlayerMovement PlayerMovement = newBoss.GetComponent<PlayerMovement>();
        if (PlayerMovement != null)
        {
            Destroy(PlayerMovement);
        }
        Boss bossScript = newBoss.AddComponent<Boss>();
        // Attach BossState script to the new boss object
        BossState bossStateScript = newBoss.AddComponent<BossState>();
        return newBoss;
    }
}
