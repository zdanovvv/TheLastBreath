using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [Header("UI")]
    public Slider bgmSlider;
    public Slider sfxSlider;
    public Toggle fullscreenToggle;

    public const string BgmKey = "bgmVolume";
    public const string SfxKey = "sfxVolume";
    public const string FullscreenKey = "fullscreen";

    // Dijalankan sekali saat game dibuka: menerapkan pengaturan tersimpan
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        GameObject go = new GameObject("SettingsBoot");
        DontDestroyOnLoad(go);
        go.AddComponent<SettingsBoot>();
    }

    // Tampilkan nilai tersimpan setiap kali panel dibuka
    void OnEnable()
    {
        if (bgmSlider != null)
            bgmSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(BgmKey, 1f));

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SfxKey, 1f));

        if (fullscreenToggle != null)
        {
            // pakai pilihan yang tersimpan; kalau belum ada, ikut kondisi layar saat ini
            bool isFull = PlayerPrefs.HasKey(FullscreenKey)
                ? PlayerPrefs.GetInt(FullscreenKey) == 1
                : Screen.fullScreen;

            fullscreenToggle.SetIsOnWithoutNotify(isFull);
        }
    }

    // ===== Dipanggil oleh UI =====
    public void SetBGM(float value)
    {
        SettingsBoot.SetMixerVolume("BGMVolume", value);
        PlayerPrefs.SetFloat(BgmKey, value);
        PlayerPrefs.Save();
    }

    public void SetSFX(float value)
    {
        SettingsBoot.SetMixerVolume("SFXVolume", value);
        PlayerPrefs.SetFloat(SfxKey, value);
        PlayerPrefs.Save();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreenMode = isFullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        PlayerPrefs.SetInt(FullscreenKey, isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }
}

// Objek bantu yang hidup terus selama game jalan
public class SettingsBoot : MonoBehaviour
{
    static AudioMixer mixer;

    void Start()
    {
        mixer = Resources.Load<AudioMixer>("MainMixer");
        if (mixer == null)
            Debug.LogWarning("MainMixer tidak ketemu. Taruh di Assets/Resources dengan nama MainMixer.");

        SetMixerVolume("BGMVolume", PlayerPrefs.GetFloat(SettingsPanel.BgmKey, 1f));
        SetMixerVolume("SFXVolume", PlayerPrefs.GetFloat(SettingsPanel.SfxKey, 1f));

        if (PlayerPrefs.HasKey(SettingsPanel.FullscreenKey))
        {
            bool full = PlayerPrefs.GetInt(SettingsPanel.FullscreenKey) == 1;
            Screen.fullScreenMode = full ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }
    }

    // Slider 0..1 diubah jadi desibel (-80..0), supaya terdengar halus
    public static void SetMixerVolume(string parameter, float value)
    {
        if (mixer == null) return;
        float dB = Mathf.Log10(Mathf.Max(value, 0.0001f)) * 20f;
        mixer.SetFloat(parameter, dB);
    }
}