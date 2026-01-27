using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFloat : MonoBehaviour
{
    public float offset, speed;
    private int move = 0;
    private float y;
    private RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        y = rt.transform.localPosition.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (move == 0)
        {
            if (rt.localPosition.y >= y + offset)
            {
                move = 1;
            }
            else
            {
                rt.localPosition += Vector3.up * speed * Time.deltaTime;
            }
        }
        else
        {
            if (transform.localPosition.y <= y - offset)
            {
                move = 0;
            }
            else
            {
                rt.localPosition += Vector3.up * -1 * speed * Time.deltaTime;
            }
        }
    }
}
