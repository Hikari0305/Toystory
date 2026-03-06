using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class TargetTopple : MonoBehaviour
{
    public enum Axis { X, Y, Z }

    [Header("回す軸と向き")]
    public Transform pivot;          // 支点（足元の空Objectがおすすめ）
    public Axis rotateAround = Axis.X;
    public bool backwards = true;

    [Header("アニメ量")]
    public float angle = 150f;
    public float toppleTime = 0.25f;
    public float resetDelay = 1.5f;
    public float resetTime = 0.3f;

    [Header("初期状態")]
    public bool startFallen = true;


    Rigidbody rb;
    bool busy;

    // 元の姿勢
    Quaternion initialRot;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (!pivot) pivot = transform;
        if (rb) rb.isKinematic = true;

        initialRot = transform.rotation;

        if (startFallen)
        {
            // 倒れた姿勢でスタート
            Vector3 axis = GetWorldAxis();
            transform.rotation = Quaternion.AngleAxis(Mathf.Abs(angle), axis) * initialRot;
        }
    }


    public void ApplyHit(Vector3 _hitPoint, Vector3 _hitDir)
    {
        if (!busy) StartCoroutine(ToppleCo());
    }

    Vector3 GetWorldAxis()
    {
        Vector3 localAxis =
            rotateAround == Axis.X ? Vector3.right :
            rotateAround == Axis.Y ? Vector3.up :
                                     Vector3.forward;

        Vector3 worldAxis = pivot.TransformDirection(localAxis).normalized;
        if (backwards) worldAxis *= -1f;
        return worldAxis;
    }

    IEnumerator ToppleCo()
    {
        busy = true;

        Vector3 axis = GetWorldAxis();

        // 目標姿勢（必ず angle 度だけ倒れる）
        Quaternion toppledRot = Quaternion.AngleAxis(Mathf.Abs(angle), axis) * initialRot;

        // 倒す（initialRot -> toppledRot）
        yield return RotateOverTime(initialRot, toppledRot, toppleTime);

        yield return new WaitForSeconds(resetDelay);

        // 起こす（toppledRot -> initialRot）
        yield return RotateOverTime(toppledRot, initialRot, resetTime);

        busy = false;
    }

    IEnumerator RotateOverTime(Quaternion from, Quaternion to, float duration)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.0001f, duration);
            float u = Mathf.Clamp01(t);

            // ちょい気持ちいい（不要なら u のままでOK）
            float ease = 1f - Mathf.Pow(1f - u, 3f);

            transform.rotation = Quaternion.Slerp(from, to, ease);
            yield return null;
        }

        // 最終姿勢を必ずピッタリ固定
        transform.rotation = to;
    }

    public void RiseUp()
    {
        if (!busy)
            StartCoroutine(RiseCo());
    }

    IEnumerator RiseCo()
    {
        busy = true;

        Vector3 axis = GetWorldAxis();
        Quaternion fallenRot = Quaternion.AngleAxis(Mathf.Abs(angle), axis) * initialRot;

        yield return RotateOverTime(fallenRot, initialRot, resetTime);

        busy = false;
    }


}






