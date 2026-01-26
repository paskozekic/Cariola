using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Keybind : MonoBehaviour
{
    public Button accelerateButton, brakeButton, turnLeftButton, turnRightButton, usePowerupButton;
    public TextMeshProUGUI accelerateText, brakeText, turnLeftText, turnRightText, usePowerupText;
    private bool canInput = false;
    private KeyCode key;
    private int keyNum;

    void OnEnable()
    {
        accelerateText.text = ((KeyCode)PlayerPrefs.GetInt("Accelerate")).ToString();
        brakeText.text = ((KeyCode)PlayerPrefs.GetInt("Brake")).ToString();
        turnLeftText.text = ((KeyCode)PlayerPrefs.GetInt("TurnLeft")).ToString();
        turnRightText.text = ((KeyCode)PlayerPrefs.GetInt("TurnRight")).ToString();
        usePowerupText.text = ((KeyCode)PlayerPrefs.GetInt("UsePowerup")).ToString();
    }

    void OnGUI()
    {
        Event e = Event.current;
        if (e.isKey && e.keyCode != KeyCode.None && e.keyCode != KeyCode.Escape && canInput)
        {
            canInput = false;
            key = e.keyCode;
            KeyPressed();
        }
    }

    public void ChangeKey(int k)
    {
        keyNum = k;
        canInput = true;
    }

    private void KeyPressed()
    {
        if (keyNum == 0)
        {
            PlayerPrefs.SetInt("Accelerate", (int)key);
            accelerateText.text = key.ToString();
            accelerateButton.interactable = true;
        }
        else if (keyNum == 1)
        {
            PlayerPrefs.SetInt("Brake", (int)key);
            brakeText.text = key.ToString();
            brakeButton.interactable = true;
        }
        else if (keyNum == 2)
        {
            PlayerPrefs.SetInt("TurnLeft", (int)key);
            turnLeftText.text = key.ToString();
            turnLeftButton.interactable = true;
        }
        else if (keyNum == 3)
        {
            PlayerPrefs.SetInt("TurnRight", (int)key);
            turnRightText.text = key.ToString();
            turnRightButton.interactable = true;
        }
        else
        {
            PlayerPrefs.SetInt("UsePowerup", (int)key);
            usePowerupText.text = key.ToString();
            usePowerupButton.interactable = true;
        }
    }
}
