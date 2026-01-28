using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI text;
    private float time = 0.0f;
    private LevelManager levelManager;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        levelManager = FindObjectOfType<LevelManager>();
    }

    void Update()
    {
        if (levelManager.gameActive)
        {
            time += Time.deltaTime;
            text.text = (Mathf.Round(time / 60)).ToString() + ":" + (time % 60).ToString("00.00");
        }
    }
}
