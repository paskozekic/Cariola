using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuCam : MonoBehaviour
{
    public float radius1 = 20f, radius2 = 2f;
    public float speed1 = 10f, speed2 = 40f;
    public Vector3 pivot1, pivot2;
    public GameObject levelSelect, characterSelect;

    private float radius, speed;
    private Vector3 pivot;
    private int move = 0;

    void Start()
    {
        radius = radius1;
        speed = speed1;
        pivot = pivot1;
        transform.position = pivot - new Vector3(0f, 0f, radius);
    }

    void Update()
    {
        if (move == 1)
        {
            if(radius > radius2)
            {
                radius -= (radius1 - radius2) * Time.deltaTime;
            }
            if(speed < speed2)
            {
                speed += (speed2 - speed1) * Time.deltaTime;
            }
            if(pivot.x < pivot2.x)
            {
                pivot += (pivot2 - pivot1) * Time.deltaTime;
            }
        }
        else if (move == 2)
        {
            if (radius < radius1)
            {
                radius += (radius1 - radius2) * Time.deltaTime;
            }
            if (speed > speed1)
            {
                speed -= (speed2 - speed1) * Time.deltaTime;
            }
            if (pivot.x > pivot1.x)
            {
                pivot -= (pivot2 - pivot1) * Time.deltaTime;
            }
        }
        transform.Rotate(new Vector3(0f, speed * Time.deltaTime, 0f), Space.World);
        transform.position = pivot + new Vector3(-1 * Mathf.Sin(transform.rotation.eulerAngles.y * Mathf.Deg2Rad) * radius, 0f, -1 * Mathf.Cos(transform.rotation.eulerAngles.y * Mathf.Deg2Rad) * radius);
    }

    public void MoveToBarn(int level)
    {
        move = 1;
        FindObjectOfType<GameManager>().level = level;
        StartCoroutine(Move1());
    }

    public void MoveToCenter()
    {
        move = 2;
        StartCoroutine(Move2());
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    IEnumerator Move1()
    {
        yield return new WaitForSeconds(1f);
        move = 0;
        radius = radius2;
        speed = speed2;
        pivot = pivot2;
        characterSelect.SetActive(true);
    }

    IEnumerator Move2()
    {
        yield return new WaitForSeconds(1f);
        move = 0;
        radius = radius1;
        speed = speed1;
        pivot = pivot1;
        levelSelect.SetActive(true);
    }
}
