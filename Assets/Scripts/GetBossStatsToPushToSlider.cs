using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetBossStatsToPushToSlider : MonoBehaviour
{
    [SerializeField] private GameObject healthSlider;
    [SerializeField] private Slider slider;
    [SerializeField] private Player stats;
    //private float maxHealth;
    // Start is called before the first frame update

    private void OnGUI()
    {
        float t = Time.deltaTime / 1f;
        slider.value = Mathf.Lerp(slider.value, stats.currentHealth, t); // Smoothly update the health slider value
    }

    void Start()
    {
        stats = GetComponent<Player>();
        healthSlider = GameObject.FindGameObjectWithTag("BossHealthBar");
        if (healthSlider != null)
        {
            slider = healthSlider.GetComponent<Slider>(); // Get the Slider component from the health slider

            if (slider != null)
            {
                slider.maxValue = stats.maxHealth; // Set the maximum value of the health slider
            }
            else
            {
                Debug.LogError("Slider component not found on the healthSlider object.");
            }
        }
        else
        {
            Debug.LogError("HealthSlider object not found with the 'HealthBar' tag.");
        }
    }

    // Update is called once per frame
    void Update()
    {
    }
}
