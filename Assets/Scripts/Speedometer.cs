using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Speedometer : MonoBehaviour
{
    public GameObject player;
    public float speedRate = 1f;
    private float speed;
    private RectTransform rt;
    
    void Start()
    {
        rt = GetComponent<RectTransform>();
    }

    
    void Update()
    {
        speed = Vector3.Magnitude(player.GetComponent<Rigidbody>().velocity);
        rt.rotation = Quaternion.Euler(0f, 0f, 180f - speed * speedRate);
    }
}
