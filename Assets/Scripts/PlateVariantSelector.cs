using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateVariantSelector : MonoBehaviour
{
    // ランダムで切り替えたい皿たち
    [SerializeField] private GameObject[] variants;

    // ランダムで1つだけ表示する
    public void ActivateRandom()
    {
        if (variants == null || variants.Length == 0)
        {
            Debug.LogError("PlateVariantSelector: variants is empty");
            return;
        }

        int r = Random.Range(0, variants.Length);

        for (int i = 0; i < variants.Length; i++)
        {
            if (variants[i] != null)
            {
                variants[i].SetActive(i == r);
            }
        }
    }
}

