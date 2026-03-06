using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ScoreManager : MonoBehaviour {
    public static ScoreManager I;
    public TMP_Text scoreText;
    public int score;

    void Awake() {
        if (I != null && I != this) { Destroy(gameObject); return; } // 複数対策　scoreManagerはいつもひとつ
        I = this;
        UpdateUI();
    }

    public void Add(int pts) { //スコアを足す すぐ画面更新
        score += pts;
        UpdateUI();
        //Debug.Log($"[Score] +{pts} => {score}");  // 呼ばれてるか可視化
    }

    public void ResetScore() { score = 0; UpdateUI(); } //ステージの初めのスコアはりせっと

    void UpdateUI() { //表示更新
        if (scoreText) scoreText.text = $"Score: {score}";
        else Debug.LogWarning("[Score] scoreText is not assigned"); //taxtが出されてない時はデバッグを出す
    }
}

//ゲーム全体のスコアをかんぎりて画面に表示