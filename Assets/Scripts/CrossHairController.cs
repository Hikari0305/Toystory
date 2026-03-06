using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairController : MonoBehaviour
{
    public RectTransform crosshair;
    public float moveRange = 1000f;

    void Update()
    {
        Vector3 tilt = Input.acceleration;

        float x = tilt.x * moveRange;
        float y = tilt.y * moveRange;

        crosshair.anchoredPosition = new Vector2(x, y);
    }
}
