using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class EndPanel : MonoBehaviour
{
    public CanvasGroup panel;
    public RectTransform window;
    public Button playAgainButton, menuButton;

    void Start()
    {
        panel.gameObject.SetActive(false);
        playAgainButton.onClick.AddListener(() => Load(SceneManager.GetActiveScene().name));
        menuButton.onClick.AddListener(() => Load("MainMenuScene"));
    }

    public void Show()
    {
        panel.gameObject.SetActive(true);
        panel.alpha = 0;
        window.localScale = Vector3.one * 0.8f;
        panel.DOFade(1, 0.3f);
        window.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    // Small delay so the button punch is visible before the scene changes.
    void Load(string scene) => DOVirtual.DelayedCall(0.3f, () => SceneManager.LoadScene(scene));
}
