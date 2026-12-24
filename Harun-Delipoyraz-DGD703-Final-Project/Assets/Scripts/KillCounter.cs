using UnityEngine;
using TMPro;
using DG.Tweening;

public class KillCounter : MonoBehaviour
{
    public TMP_Text label;

    int kills;
    Color normalColor;

    void Start() => normalColor = label.color;

    public void AddKill()
    {
        label.text = (++kills).ToString();

        label.DOKill(); transform.DOKill();
        label.color = Color.red;
        transform.localScale = Vector3.one * 1.4f;
        label.DOColor(normalColor, 0.6f);
        transform.DOScale(1f, 0.6f);
    }
}
