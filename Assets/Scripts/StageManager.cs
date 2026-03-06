using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using System;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private TextMeshProUGUI scoreText;
    private float countdownTime = 10.0f;
    public float settingCountdown = 10.0f;
    public CurtainUIController curtain;   // ← 型だけUI版に

    public GameObject[] stages;
    public GameObject ScorePanel;
    public ScoreManager scoreManager;

    private int currentStage = 0;
    private float stagetimer = 0f;
    public float timerlimit = 5f;
    private bool stagerunning = true;

    void Start()
    {
        for (int i = 0; i < stages.Length; i++) //最初にstage1だけ表示するstage[0]
        {
            if (stages[i]) stages[i].SetActive(i == currentStage);
        }
        curtain = FindObjectOfType<CurtainUIController>();
        StartCoroutine(PlayInitialOpen());
    }

    private IEnumerator PlayInitialOpen() //カーテン開いてからゲーム開始
    {
        curtain.PlayCurtainOpen();

        yield return new WaitUntil(() => curtain.IsFinished) ;
        RiseTargetsInCurrentStage();   // ★追加
        StartStageTimer();
    }

    private void StartStageTimer()
    {
        stagetimer = 0f;
        stagerunning = true;
    }

    public void NextStage()
    {
        StartCoroutine(NextStageRoutine()); // 秒数で変える
    }

    private IEnumerator NextStageRoutine() //切り替え時はカーテンを閉じてからステージをON/OFFして、開いて再開
    {
        // 1) まず閉じる
        curtain.PlayCurtainClose();
        Debug.Log(currentStage);
        yield return new WaitUntil(() => curtain.IsFinished);

        // 2) ステージ切替
        countdownTime = settingCountdown;
        if (stages[currentStage]) stages[currentStage].SetActive(false);
        currentStage++;
        Debug.Log(currentStage);

        if (currentStage >= stages.Length) //もう次のステージがなかったらresult画面へ
        {
            ShowResult();
            yield break;
        }

        // ★ロケット掃除（Stage2が終わるとき用）
        foreach (var r in GameObject.FindGameObjectsWithTag("Rocket"))
        {
            Destroy(r);
        }


        if (stages[currentStage]) stages[currentStage].SetActive(true);

        // 3) 開く → タイマー再開
        curtain.PlayCurtainOpen();
        yield return new WaitUntil(() => curtain.IsFinished);
        RiseTargetsInCurrentStage();   // ★追加
        StartStageTimer();
    }

    private void ShowResult() //ゲーム進行をやめる
    {
        stagerunning = false;

        // ★ ここが決定打
        curtain.ForceCloseAndFreeze(); //カーテン閉じたまま固定

        ScorePanel.SetActive(true); //スコアパネルを表示
        StartCoroutine(AnimateScore()); //スコアをアニメーション表示
    }


    private IEnumerator AnimateScore()
    {
        float timer = 0f;
        while(timer < settingCountdown)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / settingCountdown);
            float progress = t * t * t * t;
            float currentValue = Mathf.Lerp(0, (float)scoreManager.score, progress);

            if(scoreText != null)
            {
                scoreText.text = currentValue.ToString("F0");
            }
            yield return null;
        }
        if (scoreText != null)
        {
            scoreText.text = scoreManager.score.ToString("F0");
        }
    }

    private void RiseTargetsInCurrentStage()
    {
        if (stages[currentStage] == null) return;

        // 今ONになってるステージの子だけ起こす
        var targets = stages[currentStage].GetComponentsInChildren<TargetTopple>(true);
        foreach (var t in targets)
        {
            t.RiseUp();
        }
    }


    void Update() //時間を測って時間ごとにstageを変える
    {
        //Debug.Log(stagetimer);
        if (!stagerunning) return;

        stagetimer += Time.deltaTime; //stagetimer が timerlimit 超えたら 次のステージへ
        if (stagetimer >= timerlimit)
        {
            stagerunning = false;
            NextStage();
        }

        if (countdownTime > 0)
        {
            countdownTime -= Time.deltaTime;
            if(countdownTime < 0) countdownTime = 0;

            if (countdownText != null)
            {
                countdownText.text = countdownTime.ToString("F1");
            }
        }
    }
}
