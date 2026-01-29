using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CharacterSelect : MonoBehaviour
{
    public TMP_Dropdown enemyCount;
    public TMP_Dropdown lapCount;
    public GameObject[] vehicleModels;
    private GameManager gameManager;
    private int vehicle = 0;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        gameManager.maxEnemies = enemyCount.value + 1;
        gameManager.maxLaps = lapCount.value + 1;
        gameManager.vehicle = vehicle;
    }

    public void SetEnemyCount()
    {
        gameManager.maxEnemies = enemyCount.value + 1;
    }

    public void SetLapCount()
    {
        gameManager.maxLaps = lapCount.value + 1;
    }

    public void NextVehicle()
    {
        GameObject.Find("EventSystem").GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
        vehicleModels[vehicle].SetActive(false);
        ++vehicle;
        if (vehicle == 4) vehicle = 0;
        gameManager.vehicle = vehicle;
        vehicleModels[vehicle].SetActive(true);
    }

    public void PrevVehicle()
    {
        GameObject.Find("EventSystem").GetComponent<UnityEngine.EventSystems.EventSystem>().SetSelectedGameObject(null);
        vehicleModels[vehicle].SetActive(false);
        --vehicle;
        if (vehicle < 0) vehicle = 3;
        gameManager.vehicle = vehicle;
        vehicleModels[vehicle].SetActive(true);
    }

    public void StartLevel()
    {
        gameManager.StartLevel();
    }
}
