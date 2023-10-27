using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GM : MonoBehaviour
{
    public GameObject bossPrefab; // The prefab of your boss character
    private bool bossSpawned;
    public int enemyKilled = 0;
    // Start is called before the first frame update
    void Start()
    {
        bossSpawned = false;
    }

    // Update is called once per frame
    void Update()
    {
        // bossPrefab = GameObject.FindWithTag("Player");
        if (enemyKilled >= 18 && !bossSpawned)
        {

                spawnBoss();
                bossSpawned = true; // Set
            
        }
    }
    GameObject spawnBoss()
    {
        bossPrefab = GameObject.FindWithTag("Player");
        Vector3 bossSpawnPosition = transform.position; // Use the GM's position
        GameObject newBoss = Instantiate(bossPrefab, bossSpawnPosition, Quaternion.identity);
        PlayerMovement PlayerMovement = newBoss.GetComponent<PlayerMovement>();
        PlayerHand PlayerHand = newBoss.GetComponent<PlayerHand>();
        Rigidbody2D Rigidbody2DBoss = newBoss.GetComponent<Rigidbody2D>();
        GameObject canvas = newBoss.transform.GetChild(1).gameObject;

        if (Rigidbody2DBoss != null)
        {
            Rigidbody2DBoss.bodyType = RigidbodyType2D.Kinematic;
        }

        if (PlayerHand != null)
        {
            Destroy(PlayerHand);
        }

        if (PlayerMovement != null)
        {
            Destroy(PlayerMovement);
        }
        if (canvas != null)
        {
            Destroy(canvas);
        }

        EnableBossHealthBar();

        Boss bossScript = newBoss.AddComponent<Boss>();
        // Attach BossState script to the new boss object
        BossState bossStateScript = newBoss.AddComponent<BossState>();

        BossHand bossHand = newBoss.AddComponent<BossHand>();
        GetBossStatsToPushToSlider bossStatsToPushToSlider = newBoss.AddComponent<GetBossStatsToPushToSlider>();

        newBoss.gameObject.tag = "Boss";
        newBoss.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.tag = "BossAttack";
        newBoss.transform.GetChild(0).GetChild(0).GetChild(0).gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        return newBoss;
    }
    private void EnableBossHealthBar(){
        GameObject bossHealthBar = GameObject.FindGameObjectWithTag("BossHealthBar");
        bossHealthBar.transform.GetChild(0).gameObject.SetActive(true);
        bossHealthBar.transform.GetChild(1).gameObject.SetActive(true);
        bossHealthBar.transform.GetChild(2).gameObject.SetActive(true);
    }
}
