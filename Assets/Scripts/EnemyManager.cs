using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public int lap = 1, checkpoint = 0, powerup = 0;
    public GameObject hayBale, trashLid;
    public Transform firePointFront, firePointBack;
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
        if (trashLid.activeSelf)
        {
            trashLid.SetActive(false);
        }
        else
        {
            GetComponent<AIController>().Stun();
        }
    }

    public void PickupPowerup(int p)
    {
        powerup = p;
        StartCoroutine(UsePowerup());
    }

    IEnumerator UsePowerup()
    {
        yield return new WaitForSeconds(Random.Range(0f, 10f));
        if (powerup == 1)
        {
            GetComponent<AIController>().Turbo();
        }
        else if (powerup == 2)
        {
            Instantiate(hayBale, firePointFront.position, firePointFront.rotation);
        }
        else if (powerup == 3)
        {
            Instantiate(hayBale, firePointBack.position, firePointBack.rotation);
        }
        else
        {
            trashLid.SetActive(true);
        }
        powerup = 0;
    }
}
