using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minimap : MonoBehaviour
{
    public float minX = 0f, maxX = 100f, minY = 0f, maxY = 100f;
    public Transform player;
    public RectTransform playerMap;
    public Transform[] enemies;
    public RectTransform[] enemiesMap;

    private float minMapX, maxMapX, minMapY, maxMapY, scaleX, scaleY;
    private RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();
        minMapX = rt.sizeDelta.x / 2 * -1;
        maxMapX = rt.sizeDelta.x / 2;
        minMapY = rt.sizeDelta.y / 2 * -1;
        maxMapY = rt.sizeDelta.y / 2;
        scaleX = (maxMapX - minMapX) / (maxX - minX);
        scaleY = (maxMapY - minMapY) / (maxY - minY);
    }

    
    void Update()
    {
        playerMap.anchoredPosition = new Vector3((player.position.x - minX) * scaleX + minMapX, (player.position.z - minY) * scaleY + minMapY);
        for (int i = 0; i < enemies.Length; ++i)
        {
            enemiesMap[i].anchoredPosition = new Vector3((enemies[i].position.x - minX) * scaleX + minMapX, (enemies[i].position.z - minY) * scaleY + minMapY);
        }
    }
}
