using UnityEngine;
using DG.Tweening;

public class BreathingTitle : MonoBehaviour
{
    void Start() => transform.DOScale(1.08f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
}