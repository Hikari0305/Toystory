using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class TrolleySpawner : MonoBehaviour
{
    public GameObject trolley;
    public GameObject trolleyTarget;
    public float span = 0.0001f; 
    public float currentTime = 0f;
    private int index = 0;
    private bool firstSpawnDone = false;
    private GameObject spawnedObj;
    private List<GameObject> activeLines = new List<GameObject>();
    private float nextSpawnTime;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Update()
    {
        currentTime += Time.deltaTime;

        if (currentTime >= span)
        {
            currentTime = 0;

            GameObject[] lineObjects = GameObject.FindGameObjectsWithTag("Line");

            // ランダムなレーンを選ぶ
            int randomIndex = Random.Range(0, lineObjects.Length);

            GameObject selectedLine = lineObjects[randomIndex];

            // どっちのトロッコかランダム
            GameObject prefab = (Random.value < 0.5f) ? trolley : trolleyTarget;

            GameObject spawnedObj = Instantiate(prefab);

            var selector = spawnedObj.GetComponent<PlateVariantSelector>();
            if (selector != null)
                selector.ActivateRandom();

            // レール設定
            var cart = spawnedObj.GetComponent<Cinemachine.CinemachineDollyCart>();
            cart.m_Path = selectedLine.GetComponent<Cinemachine.CinemachineSmoothPath>();
        }
    }

}