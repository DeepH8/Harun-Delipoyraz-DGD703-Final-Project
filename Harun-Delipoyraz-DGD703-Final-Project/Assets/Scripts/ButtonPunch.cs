using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonPunch : MonoBehaviour
{
    void Start() => GetComponent<Button>().onClick.AddListener(() =>
    {
        transform.DOComplete();
        transform.DOPunchScale(Vector3.one * 0.15f, 0.3f).SetUpdate(true); // also plays while paused
    });
}