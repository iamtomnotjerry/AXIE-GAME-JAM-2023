using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    //-------------------------------------------------------------------//
    // IMPORTANT: THIS SCRIPT NEED TO BE MODIFIED FOR EACH KIND OF ENEMY //
    //-------------------------------------------------------------------//

    // Reference the skills to use below
    // Can be ignored
    

    // Start is called before the first frame update
    private void Start()
    {
        
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    //To call in another script, randomly call Attack_n() using switch case;
    void Attack(){

    }
    //Belows are for different attacks, refenrence using GetComponent<>;
    //If not used, call Attack_1() inside, add void Attack_n(){} if needing more;
    private void Attack_1(){

    }
    private void Attack_2(){

    }
    private void Attack_3(){

    }
}
