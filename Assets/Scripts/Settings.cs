using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Settings : MonoBehaviour
{
    public TMP_Dropdown resolutionButton;
    private Resolution[] resolutions;

    void Start()
    {
        resolutions = Screen.resolutions;
        List<string> res = new List<string>();
        for (int i = 0; i < resolutions.Length; ++i)
        {
            string s = resolutions[i].width + "x" + resolutions[i].height + " " + resolutions[i].refreshRateRatio.value.ToString("0.##") + " Hz";
            res.Add(s);
        }

        resolutionButton.AddOptions(res);
    }

    public void SetResolution()
    {
        Resolution res = resolutions[resolutionButton.value];
        Screen.SetResolution(res.width, res.height, true);
    }
}
