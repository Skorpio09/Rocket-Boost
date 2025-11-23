using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioMixer audioMixer;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // this is essential
            LoadVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetVolume(string parameter, float value)
    {
        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20;
        audioMixer.SetFloat(parameter, dB);
        PlayerPrefs.SetFloat(parameter, value);
        PlayerPrefs.Save();
    }

    // ✅ Put InitSlider here
    public void InitSlider(Slider slider, string parameter)
    {
        if (slider == null) return;
        slider.value = GetVolume(parameter);
        slider.onValueChanged.RemoveAllListeners();
        slider.onValueChanged.AddListener(v => SetVolume(parameter, v));
    }

    public float GetVolume(string parameter)
    {
        return PlayerPrefs.GetFloat(parameter, 1f);
    }

    private void LoadVolumes()
    {
        string[] parameters = { "Master", "Music", "SFX" };
        foreach (var p in parameters)
        {
            float value = PlayerPrefs.GetFloat(p, 1f);
            SetVolume(p, value);
        }
    }
}
