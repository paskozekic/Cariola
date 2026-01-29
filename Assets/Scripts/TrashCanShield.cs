using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashCanShield : MonoBehaviour
{
    public float rotateSpeed = 180f, disableTime = 10f;

    void OnEnable()
    {
        StartCoroutine(DisableAfterTime());
    }

    void Update()
    {
        transform.Rotate(new Vector3(0f, rotateSpeed * Time.deltaTime, 0f), Space.Self);
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }

    IEnumerator DisableAfterTime()
    {
        yield return new WaitForSeconds(disableTime);
        gameObject.SetActive(false);
    }
}
