using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashScreen : MonoBehaviour
{
    public RectTransform logo;
    public Image barFill;

    public AudioSource sfx;
    public AudioClip completedClip;


    private void Start()
    {
        logo.localScale = Vector3.zero;

        barFill.fillAmount = 0;

        DOTween.Sequence()
            .Append(logo.DOScale(1f, 1f).SetEase(Ease.OutBack))
            .Append(barFill.DOFillAmount(1f, 3f))
            .AppendCallback(() => sfx.PlayOneShot(completedClip))
            .Join(logo.DOPunchScale(Vector3.one * 0.2f, 1f, 5, 1f))
            .OnComplete(() => SceneManager.LoadScene("MainMenuScene"));
    }
}
