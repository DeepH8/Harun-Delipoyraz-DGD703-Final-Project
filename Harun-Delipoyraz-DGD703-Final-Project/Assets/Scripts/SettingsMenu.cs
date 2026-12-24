using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class SettingsMenu : MonoBehaviour
{
    public CanvasGroup panel;
    public RectTransform window;
    public Button settingsButton, backButton;
    public Slider volumeSlider;
    public Toggle musicToggle;
    public TMP_Dropdown qualityDropdown;
    public AudioSource music;

    void Start()
    {
        panel.gameObject.SetActive(false);
        settingsButton.onClick.AddListener(Open);
        backButton.onClick.AddListener(Close);

        volumeSlider.value = AudioListener.volume;
        volumeSlider.onValueChanged.AddListener(v => AudioListener.volume = v);

        if (music) // the tank scene has no music
        {
            musicToggle.isOn = !music.mute;
            musicToggle.onValueChanged.AddListener(on => music.mute = !on);
        }

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.value = QualitySettings.GetQualityLevel();
        qualityDropdown.onValueChanged.AddListener(QualitySettings.SetQualityLevel);
    }

    void Open()
    {
        panel.DOKill(); window.DOKill();
        panel.gameObject.SetActive(true);
        panel.alpha = 0;
        window.localScale = Vector3.one * 0.8f;
        // SetUpdate(true) = also runs while the game is paused
        panel.DOFade(1, 0.3f).SetUpdate(true);
        window.DOScale(1, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    void Close()
    {
        panel.DOKill(); window.DOKill();
        panel.DOFade(0, 0.15f).SetUpdate(true);
        window.DOScale(0.8f, 0.15f).SetEase(Ease.InBack).SetUpdate(true)
            .OnComplete(() => panel.gameObject.SetActive(false));
    }
}