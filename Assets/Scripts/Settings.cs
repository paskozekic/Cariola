using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public TMP_Dropdown resolutionButton;
    public Slider soundSlider, musicSlider;
    private Resolution[] allResolutions;
    private List<Resolution> resolutions = new List<Resolution>();
    private AudioManager audioManager;

    void Start()
    {
        string s1 = "", s2 = "";
        allResolutions = Screen.resolutions;
        List<string> res = new List<string>();
        for (int i = 0; i < allResolutions.Length; ++i)
        {
            s2 = allResolutions[i].width + "x" + allResolutions[i].height;
            if (s2 != s1)
            {
                res.Add(s2);
                resolutions.Add(allResolutions[i]);
            }
            s1 = s2;
        }
        resolutionButton.AddOptions(res);
        for (int i = 0; i < res.Count; ++i)
        {
            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                resolutionButton.value = i;
                resolutionButton.RefreshShownValue();
            }
        }

        audioManager = FindObjectOfType<AudioManager>();
        soundSlider.value = PlayerPrefs.GetFloat("SoundVolume");
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
    }

    public void SetResolution()
    {
        Resolution res = resolutions[resolutionButton.value];
        Screen.SetResolution(res.width, res.height, true);
    }

    public void SetSoundVolume()
    {
        PlayerPrefs.SetFloat("SoundVolume", soundSlider.value);
        audioManager.ChangeVolumeSound(soundSlider.value);
    }

    public void SetMusicVolume()
    {
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        audioManager.ChangeVolumeMusic(musicSlider.value);
    }
}
