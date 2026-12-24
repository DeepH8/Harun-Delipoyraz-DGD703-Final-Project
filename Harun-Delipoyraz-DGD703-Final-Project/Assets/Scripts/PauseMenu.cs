using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class PauseMenu : MonoBehaviour
{
    public CanvasGroup panel;
    public RectTransform window;
    public Button pauseButton, resumeButton, menuButton;

    void Start()
    {
        panel.gameObject.SetActive(false);
        pauseButton.onClick.AddListener(Pause);
        resumeButton.onClick.AddListener(Resume);
        menuButton.onClick.AddListener(() => DOVirtual.DelayedCall(0.3f, ToMenu));
    }

    void Pause()
    {
        Time.timeScale = 0;
        panel.DOKill(); window.DOKill();
        panel.gameObject.SetActive(true);
        panel.alpha = 0;
        window.localScale = Vector3.one * 0.8f;
        // SetUpdate(true) = run on unscaled time, since the game is paused
        panel.DOFade(1, 0.3f).SetUpdate(true);
        window.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    void Resume()
    {
        Time.timeScale = 1;
        panel.DOKill(); window.DOKill();
        panel.DOFade(0, 0.15f);
        window.DOScale(0.8f, 0.15f).SetEase(Ease.InBack)
            .OnComplete(() => panel.gameObject.SetActive(false));
    }

    void ToMenu()
    {
        Time.timeScale = 1; // unpause, or the next scene starts frozen
        SceneManager.LoadScene("MainMenuScene");
    }
}
