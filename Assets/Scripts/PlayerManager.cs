using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public TextMeshProUGUI positionNumber, positionText, enemyCountText, lapText;
    private int lap = 1, checkpoint = 0, position = 1;
    public Transform nextCheckpoint;
    private LevelManager levelManager;
    private GameManager gameManager;
    private EnemyManager enemy;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        enemyCountText.text = (levelManager.maxEnemies + 1).ToString();
    }

    void Update()
    {
        position = 1;
        for (int i = 0; i < levelManager.maxEnemies; ++i)
        {
            enemy = levelManager.enemies[i];
            if (enemy.lap == lap)
            {
                if (enemy.checkpoint == checkpoint)
                {
                    if (Vector3.Distance(transform.position, nextCheckpoint.position) > Vector3.Distance(enemy.gameObject.transform.position, nextCheckpoint.position))
                    {
                        ++position;
                    }
                }
                else if (enemy.checkpoint > checkpoint) ++position;
            }
            else if (enemy.lap > lap) ++position;
        }
        positionNumber.text = position.ToString();
        if (position == 1)
        {
            positionText.text = "st";
            positionNumber.color = Color.green;
            positionText.color = Color.green;
        }
        else if (position == 2)
        {
            positionText.text = "nd";
            positionNumber.color = Color.yellow;
            positionText.color = Color.yellow;
        }
        else if (position == 3)
        {
            positionText.text = "rd";
            positionNumber.color = new Color32(255, 128, 0, 255);
            positionText.color = new Color32(255, 128, 0, 255);
        }
        else
        {
            positionText.text = "th";
            positionNumber.color = new Color32(0, 133, 255, 255);
            positionText.color = new Color32(0, 133, 255, 255);
        }
        lapText.text = "Lap:\n" + lap.ToString() + "/" + levelManager.maxLaps.ToString();
    }

    public void CheckpointPass(int number, Transform next)
    {
        if (number == 0 && checkpoint == levelManager.maxCheckpoints)
        {
            ++lap;
            checkpoint = 0;
            nextCheckpoint = next;
            if (lap == levelManager.maxLaps)
            {
                //WIN
            }
        }
        else if (number == checkpoint + 1)
        {
            ++checkpoint;
            nextCheckpoint = next;
        }
    }
}
