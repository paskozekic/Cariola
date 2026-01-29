using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HayBale : MonoBehaviour
{
    public float destroyTimer = 5f, speed = 2f, rotateSpeed = 90f;
    public Transform hayBale;

    void Start()
    {
        StartCoroutine(DestroyAfterTime());
    }

    void Update()
    {
        hayBale.Rotate(new Vector3(rotateSpeed * Time.deltaTime, 0f, 0f));
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider obj)
    {
        if (obj.tag == "fence") Destroy(gameObject);
        PlayerManager player = obj.gameObject.GetComponent<PlayerManager>();
        if (player != null)
        {
            player.Stun();
            Destroy(gameObject);
        }
        EnemyManager enemy = obj.gameObject.GetComponent<EnemyManager>();
        if (enemy != null)
        {
            enemy.Stun();
            Destroy(gameObject);
        }
    }

    IEnumerator DestroyAfterTime()
    {
        yield return new WaitForSeconds(destroyTimer);
        if (gameObject != null) Destroy(gameObject);
    }
}
