using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Summary : MonoBehaviour
{
    [SerializeField] private int playerScore;
    [SerializeField] TMP_Text scoreText;
    [SerializeField] private int playerTime; //Import int type
    [SerializeField] TMP_Text timeText;
    [SerializeField] private int playerCoins;
    [SerializeField] TMP_Text coinsText;
    // Start is called before the first frame update
    void Start()
    {
        scoreText.text = playerScore.ToString();
        timeText.text = ConvertTime(playerTime);
        coinsText.text = playerCoins.ToString();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Change to loading screen");
        }
    }
    private string ConvertTime(int timeToConvert)
    {
        int hour = 0;
        int minute = 0;
        int second = 0;
        second = timeToConvert % 60;
        minute = timeToConvert / 60;
        hour = minute / 60;
        if (hour > 0)
        {
            minute -= 60 * hour;
            return hour + ":" + minute + ":" + second;
        }
        else return minute + ":" + second;
    }
}
