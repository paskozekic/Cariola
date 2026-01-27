using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPowerup : MonoBehaviour
{
    public GameObject milk, hayUp, hayDown, trashLid;

    public void UpdatePowerup(int powerup)
    {
        if (powerup == 0)
        {
            milk.SetActive(false);
            hayUp.SetActive(false);
            hayDown.SetActive(false);
            trashLid.SetActive(false);
        }
        else if (powerup == 1)
        {
            milk.SetActive(true);
            hayUp.SetActive(false);
            hayDown.SetActive(false);
            trashLid.SetActive(false);
        }
        else if (powerup == 2)
        {
            milk.SetActive(false);
            hayUp.SetActive(true);
            hayDown.SetActive(false);
            trashLid.SetActive(false);
        }
        else if (powerup == 3)
        {
            milk.SetActive(false);
            hayUp.SetActive(false);
            hayDown.SetActive(true);
            trashLid.SetActive(false);
        }
        else
        {
            milk.SetActive(false);
            hayUp.SetActive(false);
            hayDown.SetActive(false);
            trashLid.SetActive(true);
        }
    }
}
