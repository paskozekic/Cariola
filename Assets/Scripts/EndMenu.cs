using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenu : MonoBehaviour
{
    public TextMeshProUGUI title, position;

    void Start()
    {
        UnityEngine.Cursor.visible = true;
        int place = FindObjectOfType<LevelManager>().finalPlace;
        if (place == 1)
        {
            title.text = "YOU WON!";
            title.color = Color.green;
            position.text = "1st place";
            position.color = Color.green;
        }
        else if (place == 2)
        {
            title.text = "YOU LOST!";
            title.color = Color.red;
            position.text = "2nd place";
            position.color = Color.yellow;
        }
        else if (place == 3)
        {
            title.text = "YOU LOST!";
            title.color = Color.red;
            position.text = "3rd place";
            position.color = new Color32(255, 128, 0, 255);
        }
        else
        {
            title.text = "YOU LOST!";
            title.color = Color.red;
            position.text = place.ToString() + "th place";
            position.color = new Color32(0, 133, 255, 255);
        }
    }

    public void Restart()
    {
        UnityEngine.Cursor.visible = false;
        FindObjectOfType<AudioManager>().StopAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Exit()
    {
        Time.timeScale = 1f;
        FindObjectOfType<AudioManager>().StopAll();
        FindObjectOfType<AudioManager>().Play("MainMenu");
        SceneManager.LoadScene(1);
    }
}
