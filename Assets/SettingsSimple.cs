using UnityEngine;
using UnityEngine.UI;

public class SettingsSimple : MonoBehaviour
{
    public AudioSource music;
    public Slider musicSlider;
    public Toggle muteToggle;

    void Start()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetVolume);

        if (muteToggle != null)
            muteToggle.onValueChanged.AddListener(SetMute);
    }

    void SetVolume(float value)
    {
        if (music != null && !muteToggle.isOn)
            music.volume = value;
    }

    void SetMute(bool isMuted)
    {
        if (music != null)
            music.mute = isMuted;
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
