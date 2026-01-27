using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int maxLaps, maxEnemies;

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
        if (!PlayerPrefs.HasKey("SoundVolume"))
        {
            PlayerPrefs.SetFloat("SoundVolume", 0.9f);
            PlayerPrefs.SetFloat("MusicVolume", 0.9f);
        }
    }

    
    void Update()
    {
        
    }

    public void LoadLevel(int lvl)
    {
        StartCoroutine(LoadLevelDelay(lvl));
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    IEnumerator LoadLevelDelay(int lvl)
    {
        Fade fade = FindObjectOfType<Fade>(includeInactive: true);
        fade.gameObject.SetActive(true);
        if (lvl == 0) UnityEngine.Cursor.visible = true;
        else UnityEngine.Cursor.visible = false;
        yield return new WaitForSeconds(fade.duration);
        SceneManager.LoadScene(lvl);
    }
}
