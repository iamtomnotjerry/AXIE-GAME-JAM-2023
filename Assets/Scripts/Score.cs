using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;

    [ContextMenu("Increase Score")]
    public void AddScore()
    {
        playerScore = playerScore + 1;
        scoreText.text = playerScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        // You can add additional logic here if needed
    }
}
