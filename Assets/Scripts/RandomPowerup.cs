using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomPowerup : MonoBehaviour
{
    public float rotateSpeed = 10f, respawnTime = 60f;
    private bool canPickup = true;
    private MeshRenderer mr;

    void Start()
    {
        mr = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        transform.Rotate(new Vector3(rotateSpeed * Time.deltaTime, rotateSpeed / 2f * Time.deltaTime, rotateSpeed * Mathf.Sin(Time.time) * Time.deltaTime));
    }

    void OnTriggerEnter(Collider obj)
    {
        if (!canPickup) return;
        PlayerManager player = obj.gameObject.GetComponent<PlayerManager>();
        if (player != null)
        {
            canPickup = false;
            int r = UnityEngine.Random.Range(1, 5);
            player.PickupPowerup(r);
            StartCoroutine(Respawn());
        }
        EnemyManager enemy = obj.gameObject.GetComponent<EnemyManager>();
        if (enemy != null)
        {
            canPickup = false;
            int r = UnityEngine.Random.Range(1, 5);
            enemy.PickupPowerup(r);
            StartCoroutine(Respawn());
        }
    }

    IEnumerator Respawn()
    {
        GetComponent<AudioSource>().Play();
        mr.enabled = false;
        yield return new WaitForSeconds(respawnTime);
        mr.enabled = true;
        canPickup = true;
    }
}
