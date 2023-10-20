using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreSystem : MonoBehaviour
{
    public static GameObject Enemy;
    public static GameObject Player;
    public static Collider2D playerHitBox;
    public static float playerScore = 0;
    public static float playerTime = 0;
    private float totalDamage = 0; //totalDMG of player
    private int hitsReceived = 0; //Number of attacks player received
    private int hitsFired = 0; //Number of attacks Enemy had fire
    /* Here is how score system will work
     * Call CalculteScore() at start of summary
     */
    private void Start()
    {
        Enemy = GameObject.FindWithTag("Enemy");
        Player = GameObject.FindWithTag("Player");
        Vector3 weaponPos = Enemy.GetComponentInChildren<Transform>().position; //Get position of projectile ?
        playerHitBox = Player.GetComponent<Collider2D>();
    }
    //Score = -time + dps + dodged + reaction + potionsNotUsed + HP (lower is better)   
    void Update()
    {
        /*
        Timer();
        TotalDamage();
        Dodged();
        if (Enemy.GetComponent<EnterEnemyScriptNamHere>().killed)
        {
            Debug.Log(playerTime); //insert the script to print out playerTime
            playerTime = 0;
            Debug.Log(totalDamage / playerTime); //insert the script to use DPS
            totalDamage = 0;
            Debug.Log(hitsFired - hitsReceived); //insert the script to use hits Dodged
            hitsReceived = 0;
            //change hitsFired to 0 in EnemyScript as well;
        }
        */
    }
    /*---------------------------------------------------------------------
    private void Timer()
    {
        
        playerTime += Time.deltaTime;
    
    }
    -----------------------------------------------------------------------
    private void TotalDamage() //calculate the total damage of player
    {
        if (Enemy.GetComponent<NameOfEnemyScript>().GetHit())
        {
            totalDamage += Player.GetComponent<NameOfPlayerScript>.damage;
        }
    }
    ------------------------------------------------------------------------
    // Please insert a projectile counter into Enemy script
    private void Dodged()
    {
        if (Player.GetComponent<NameOfPlayerScript>().GetHit())
        {
            hitsReceived++;
        }
        hitsFired = Enemy.GetComponent<NameOfEnemyScript>().attackCounter //Change this according to how the Enemy is programmed
    }

    */
}
