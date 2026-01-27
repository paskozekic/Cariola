using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    public TMP_Dropdown enemyCount;
    public TMP_Dropdown lapCount;
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        gameManager.maxEnemies = enemyCount.value + 1;
        gameManager.maxLaps = lapCount.value + 1;
    }

    public void SetEnemyCount()
    {
        gameManager.maxEnemies = enemyCount.value + 1;
    }

    public void SetLapCount()
    {
        gameManager.maxLaps = lapCount.value + 1;
    }
}
