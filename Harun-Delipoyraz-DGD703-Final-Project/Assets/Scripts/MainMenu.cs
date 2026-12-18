using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class MainMenu : MonoBehaviour
{
    public Button playButton, quitButton;

    // Small delay so the button punch is visible first.
    void Start()
    {
        playButton.onClick.AddListener(() => DOVirtual.DelayedCall(0.3f, () => SceneManager.LoadScene("TankGameplay")));
        quitButton.onClick.AddListener(() => DOVirtual.DelayedCall(0.3f, () =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            Application.Quit();
        }));
    }
}
