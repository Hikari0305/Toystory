using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CurtainUIController : MonoBehaviour
{
    public Animator animator;                  // Canvas か CurtainRoot の Animator
    public string openTrigger = "Open";
    public string closeTrigger = "Close";

    public bool IsFinished { get; private set; } = true;   // curtainの動作が終わっているかどうか


    public void ForceCloseAndFreeze()  //Animatorを矯正で完全停止 Result画面で勝手に開いちゃうための対策
    {
        // Animatorを止める
        animator.enabled = false;
    }

    public void PlayCurtainOpen() //カーテンを開く
    {
        IsFinished = false;
        animator.SetTrigger(openTrigger);
    }

    public void PlayCurtainClose() //カーテンを閉じる
    {
        IsFinished = false;
        animator.SetTrigger(closeTrigger);
    }

    // Animationが終わったらAnimation Event から呼ぶ
    public void OnCurtainOpened()
    {
        IsFinished = true;
        Debug.Log("カーテン開いたよ！");
    }
    
    // ★Animation Event から呼ぶ
    public void OnCurtainClosed()
    {
        IsFinished = true;
        Debug.Log("カーテン閉じたよ！");

    }
}
