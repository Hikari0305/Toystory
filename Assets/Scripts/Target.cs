using UnityEngine;
using TMPro;
using System.Collections;

public class Target : MonoBehaviour
{
    [Header("点数設定")]
    public int pointValue = 10;  // この的の点数

    [Header("参照設定")]
    public TextMeshPro textMesh; // 子オブジェクトのTextMeshPro参照

    void Start()
    {
        // ★いま表示されてる皿の点数を読む
        var scores = GetComponentsInChildren<PlateScore>(true);
        foreach (var s in scores)
        {
            if (s.gameObject.activeInHierarchy)
            {
                pointValue = s.score;
                break;
            }
        }

        // TextMeshProに最初に点数を表示
        if (textMesh != null)
        {
            textMesh.text = pointValue.ToString();
        }
        else
        {
            Debug.LogWarning($"{gameObject.name} に TextMeshPro が設定されていません");
        }
    }

    // 弾が当たったときに呼び出す処理
public void Hit()
{
    Debug.Log($"{gameObject.name} がヒット！ +{pointValue}点");

    if (ScoreManager.I != null)
        ScoreManager.I.Add(pointValue);
}
    public IEnumerator DestroyTrolley()
    {
        yield return new WaitForSeconds(2f);
        Destroy (this.gameObject);
    }
    public void DestroyTarget()
    {
        StartCoroutine(DestroyTrolley());
    }

}
//当たると点数が入る「的オブジェクト」