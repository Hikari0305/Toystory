using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RocketManager : MonoBehaviour
{
    public GameObject rocketPrefab;
    public Transform[] spawnPoint;
    public float minInterval = 2f;
    public float maxInterval = 8f;

    Coroutine loop;

    void OnEnable()
    {
        loop = StartCoroutine(SpawnLoop());
    }

    void OnDisable()
    {
        if (loop != null) StopCoroutine(loop);
        CancelInvoke(); // 念のため
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            float interval = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(interval);

            Instantiate(rocketPrefab, spawnPoint[Random.Range(0, spawnPoint.Length)].position, Quaternion.identity);
        }
    }
}

