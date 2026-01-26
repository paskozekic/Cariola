using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("Accelerate"))
        {
            PlayerPrefs.SetInt("Accelerate", (int)KeyCode.UpArrow);
            PlayerPrefs.SetInt("Brake", (int)KeyCode.DownArrow);
            PlayerPrefs.SetInt("TurnLeft", (int)KeyCode.LeftArrow);
            PlayerPrefs.SetInt("TurnRight", (int)KeyCode.RightArrow);
            PlayerPrefs.SetInt("UsePowerup", (int)KeyCode.Space);
        }
    }

    
    void Update()
    {
        
    }

    public void LoadLevel(int lvl)
    {
        SceneManager.LoadScene(lvl);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
