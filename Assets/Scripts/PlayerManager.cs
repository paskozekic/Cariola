using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public TextMeshProUGUI positionNumber, positionText, enemyCountText, lapText;
    private int lap = 1, checkpoint = 0, position = 1;
    public int powerup = 0;
    public Transform nextCheckpoint, firePointFront, firePointBack;
    public GameObject hayBale, trashLid;
    private LevelManager levelManager;
    private GameManager gameManager;
    private EnemyManager enemy;
    private UIPowerup powerupUI;
    private KeyCode use;
    private AudioManager audioManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        gameManager = FindObjectOfType<GameManager>();
        audioManager = FindObjectOfType<AudioManager>();
        enemyCountText.text = (gameManager.maxEnemies + 1).ToString();
        use = (KeyCode)PlayerPrefs.GetInt("UsePowerup");
        powerupUI = FindObjectOfType<UIPowerup>();
        FindObjectOfType<Minimap>().player = transform;
        FindObjectOfType<Speedometer>().player = gameObject;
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

        if (Input.GetKeyDown(use) && powerup != 0 && levelManager.gameActive)
        {
            int p = powerup;
            powerup = 0;
            powerupUI.UpdatePowerup(powerup);
            UsePowerup(p);
        }
    }

    public void CheckpointPass(int number, Transform next)
    {
        if (number == 0 && checkpoint == levelManager.maxCheckpoints)
        {
            ++lap;
            checkpoint = 0;
            nextCheckpoint = next;
            if (lap > levelManager.maxLaps)
            {
                GetComponent<car>().canMove = false;
                if (position == 1) audioManager.Play("Win");
                else audioManager.Play("Lose");
                levelManager.EndGame(position);
            }
        }
        else if (number == checkpoint + 1)
        {
            ++checkpoint;
            nextCheckpoint = next;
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
            GetComponent<car>().stunned = true;
            audioManager.Play("Stun");
            StartCoroutine(StunEnd());
        }
    }

    public void PickupPowerup(int p)
    {
        powerup = p;
        powerupUI.UpdatePowerup(p);
    }

    public void UsePowerup(int p)
    {
        if (p == 1)
        {
            GetComponent<car>().drivespeed *= 2f;
            GetComponent<car>().maxSpeed *= 2f;
            audioManager.Play("Powerup");
            StartCoroutine(Turbo());
        }
        else if (p == 2)
        {
            Instantiate(hayBale, firePointFront.position, firePointFront.rotation);
            audioManager.Play("Powerup");
        }
        else if (p == 3)
        {
            Instantiate(hayBale, firePointBack.position, firePointBack.rotation);
            audioManager.Play("Powerup");
        }
        else if (p == 4)
        {
            trashLid.SetActive(true);
            audioManager.Play("Shield");
        }
        
    }

    IEnumerator StunEnd()
    {
        yield return new WaitForSeconds(2f);
        GetComponent<car>().stunned = false;
    }

    IEnumerator Turbo()
    {
        yield return new WaitForSeconds(5f);
        GetComponent<car>().drivespeed /= 2f;
        GetComponent<car>().maxSpeed /= 2f;
    }
}
