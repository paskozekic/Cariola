using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Fade : MonoBehaviour
{
    public float duration = 1.0f;
    private int state = 0;
    public Image image;

    void OnEnable()
    {
        ++state;
        if (state == 1)
        {
            image.color = new Color(0f, 0f, 0f, 1f);
            image.CrossFadeAlpha(0f, duration, false);
            StartCoroutine(Delay());
        }
        else if (state == 2) image.CrossFadeAlpha(1f, duration, false);
    }

    IEnumerator Delay()
    {
        yield return new WaitForSecondsRealtime(duration);
        gameObject.SetActive(false);
    }
}
