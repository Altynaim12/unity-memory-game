using UnityEngine;
using UnityEngine.UI;

public class InGameSettingsUI : MonoBehaviour
{
    public GameObject settingsPanel;
    public Slider musicSlider;
    public Toggle muteToggle;

    private AudioSource musicSource;

    void Start()
    {
        musicSource = FindObjectOfType<AudioSource>();

        settingsPanel.SetActive(false);

        if (musicSource != null)
        {
            musicSlider.value = musicSource.volume;
            muteToggle.isOn = musicSource.mute;

            musicSlider.onValueChanged.AddListener(v => musicSource.volume = v);
            muteToggle.onValueChanged.AddListener(m => musicSource.mute = m);
        }
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }
}
