using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GM : MonoBehaviour
{
    public float speedBoss;
    public GameObject bossPrefab; // The prefab of your boss character
    private GameObject nextLvlButton; // The next lvl button
    private Player boss; // Confusing, but this holds the boss Stats
    [SerializeField] private EnemyGrade enemyGrade;
    private bool bossSpawned;
    public int enemyKilled = 0;
    private void Awake()
    {
        nextLvlButton = GameObject.FindWithTag("Finish");
        nextLvlButton.SetActive(false);
    }
    // Start is called before the first frame update
    void Start()
    {
        bossSpawned = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyKilled >= 18 && !bossSpawned)
        {
            //Get the boss HP component
            boss = GameObject.FindWithTag("Boss").GetComponent<Player>();
        }
        if (!bossSpawned) { return; } // Guard clause of whether the boss is spawned or not;
        //Event boss dies
        if (boss.currentHealth <= 0 && boss.gameObject != null)
        {
            nextLvlButton.SetActive(true);
            Destroy(boss.gameObject);
            Time.timeScale = 0f;
        }
    }
    public GameObject spawnBoss()
    {
        bossPrefab = GameObject.FindWithTag("Player");
        Vector3 bossSpawnPosition = transform.position; // Use the GM's position
        GameObject newBoss = Instantiate(bossPrefab, bossSpawnPosition, Quaternion.identity);
        PlayerMovement PlayerMovement = newBoss.GetComponent<PlayerMovement>();
        PlayerHand PlayerHand = newBoss.GetComponent<PlayerHand>();
        Rigidbody2D Rigidbody2DBoss = newBoss.GetComponent<Rigidbody2D>();
        GameObject canvas = newBoss.transform.GetChild(1).gameObject;
        Player player = newBoss.GetComponent<Player>();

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
            speedBoss = PlayerMovement.speed * 0.75f;
            Destroy(PlayerMovement);
        }
        if (canvas != null)
        {
            Destroy(canvas);
        }
        if (player != null)
        {
            Destroy(player);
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
        //... push bossprefab to enemyspawners list
        //... 
        bossSpawned = true;
        return newBoss;
    }
    private void EnableBossHealthBar(){
        GameObject bossHealthBar = GameObject.FindGameObjectWithTag("BossHealthBar");
        bossHealthBar.transform.GetChild(0).gameObject.SetActive(true);
        bossHealthBar.transform.GetChild(1).gameObject.SetActive(true);
        bossHealthBar.transform.GetChild(2).gameObject.SetActive(true);
    }
}
