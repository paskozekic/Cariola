using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int maxCheckpoints = 0, maxLaps, maxEnemies, vehicle;
    public TextMeshProUGUI countdown;
    public GameObject endScreen;
    public GameObject[] playerVehicles;
    public EnemyManager[] enemies;
    public bool gameActive = false;
    public int finalPlace = 1;
    private AudioManager audioManager;

    void Start()
    {
        Time.timeScale = 0f;
        GameManager gameManager = FindObjectOfType<GameManager>();
        audioManager = FindObjectOfType<AudioManager>();
        maxLaps = gameManager.maxLaps;
        maxEnemies = gameManager.maxEnemies;
        vehicle = gameManager.vehicle;
        playerVehicles[vehicle].SetActive(true);
        for (int i = 0; i < maxEnemies; ++i)
        {
            enemies[i].gameObject.SetActive(true);
        }
        audioManager.Play("Background");
        audioManager.Play("FarmSounds");
        StartCoroutine(StartGame());
    }

    void Update()
    {
        
    }

    public void SetCheckpoint(int checkpoint)
    {
        maxCheckpoints = Math.Max(maxCheckpoints, checkpoint);
    }

    public void EndGame(int place)
    {
        gameActive = false;
        finalPlace = place;
        endScreen.SetActive(true);
    }

    IEnumerator StartGame()
    {
        yield return new WaitForSecondsRealtime(1f);
        audioManager.Play("RaceStart");
        countdown.text = "3";
        countdown.color = Color.red;
        countdown.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
        countdown.text = "2";
        countdown.color = new Color(1f, 0.5f, 0f);
        yield return new WaitForSecondsRealtime(1f);
        countdown.text = "1";
        countdown.color = new Color32(255, 232, 119, 255);
        yield return new WaitForSecondsRealtime(1f);
        countdown.text = "GO!";
        countdown.color = Color.green;
        gameActive = true;
        Time.timeScale = 1f;
        yield return new WaitForSecondsRealtime(1f);
        countdown.gameObject.SetActive(false);
    }
}
