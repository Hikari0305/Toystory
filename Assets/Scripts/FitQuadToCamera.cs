using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteAlways]
public class FitQuadToCamera : MonoBehaviour
{
    public Camera cam;
    public float distance = 50f;
    void LateUpdate()
    {
        if(!cam)cam = Camera.main;
        var t = transform;
        t.position = cam.transform.position + cam.transform.forward * distance; //常にカメラの正面
        t.rotation = cam.transform.rotation;

        float h = 2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * distance;
        float w = h * cam.aspect;
        t.localScale = new Vector3(w,h,1f);
    }
}

//背景quadをカメラにフィットさせ続けるため