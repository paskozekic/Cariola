using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public int lap = 1, checkpoint = 0, powerup = 0;
    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
    }

    public void CheckpointPass(int number)
    {
        if (number == 0 && checkpoint == levelManager.maxCheckpoints)
        {
            ++lap;
            checkpoint = 0;
        }
        else if (number == checkpoint + 1)
        {
            ++checkpoint;
        }
    }

    public void Stun()
    {

    }

    public void PickupPowerup(int p)
    {
        powerup = p;
    }
}
