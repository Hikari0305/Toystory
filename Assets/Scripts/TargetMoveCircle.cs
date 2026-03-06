using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class TargetMoveCircle : MonoBehaviour
{
    public float speed;
    public float sphere;
    private Vector3 startposition;
    private float direction = 1f;
    // Start is called before the first frame update
    void Start()
    {
        startposition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        float x = Mathf.Sin(Time.time * speed) * sphere / 2;
        float y = Mathf.Cos(Time.time * speed) * sphere / 2 * 0.5f;
        transform.localPosition = startposition + new Vector3(x, y, 0);
        //transform.localPosition += Vector3.right * direction * speed;
        if(Mathf.Abs(transform.localPosition.x- startposition.x) >= sphere / 2)
        {
            direction *= -1f;
        }
    }
}