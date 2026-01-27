using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int number = 0;
    public Transform nextCheckpoint;

    void Start()
    {
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        levelManager.SetCheckpoint(number);
    }

    private void OnCollisionEnter(Collision obj)
    {
        PlayerManager player = obj.gameObject.GetComponent<PlayerManager>();
        if (player != null)
        {
            player.CheckpointPass(number, nextCheckpoint);
        }
    }
}
