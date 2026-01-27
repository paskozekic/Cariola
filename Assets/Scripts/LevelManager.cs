using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public int maxCheckpoints = 0, maxLaps, maxEnemies;
    public EnemyManager[] enemies;

    void Start()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        maxLaps = gameManager.maxLaps;
        maxEnemies = gameManager.maxEnemies;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetCheckpoint(int checkpoint)
    {
        maxCheckpoints = Math.Max(maxCheckpoints, checkpoint);
    }
}
