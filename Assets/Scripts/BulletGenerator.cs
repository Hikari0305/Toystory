using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpherGenerator : MonoBehaviour
{
    public GameObject SpherePrefab; //弾のprefab
    public float muzzleImpulse = 40f;   //飛ばす強さ

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //左クリックされたら弾を飛ばす
        {
            Vector3 tilt = Input.acceleration;
            Vector3 worldDir = Camera.main.transform.forward + Camera.main.transform.right * tilt.x + Camera.main.transform.up * tilt.y;
            worldDir.Normalize();
            // 飛ばす方向
            //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            // カメラの前方向 + 傾き
            //Vector3 worldDir = Camera.main.transform.forward + tilt;worldDir.Normalize();
            //worldDir = ray.direction.normalized;

            // 弾の生成位置：カメラの少し前（位置ズレを無くす）
            Vector3 spawnPos = Camera.main.transform.position + worldDir * 0.25f;

            // 弾の向きも揃える
            Quaternion spawnRot = Quaternion.LookRotation(worldDir);

            // 位置と回転を指定して弾を生成
            GameObject sphere = Instantiate(SpherePrefab, spawnPos, spawnRot);

            // 発射
            var sc = sphere.GetComponent<BulletController>();
            if (sc) sc.Shoot(worldDir * muzzleImpulse); //shootを呼び出して飛ばす
        }
    }
}

//マウスをクリックした方向に弾を生成して前に飛ばす