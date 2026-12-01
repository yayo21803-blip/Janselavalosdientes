using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioMixer mixer;

    [Header("UI Sounds")]
    public AudioSource uiAudioSource;
    public AudioClip buttonSound;

    [Header("Background Music")]
    public AudioSource menuMusic;
    public AudioSource gameMusic;
    public AudioSource gameOverMusic;

    private Slider volumeSlider;
    private Slider sfxSlider;

    private const string MixerKey = "MusicVol";
    private const string SFXMixerKey = "SFXVol";

    private const string SaveKey = "GameMusicVolume";
    private const string SFXSaveKey = "GameSFXVolume";

    private string currentMusic = "";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            float savedVolume = PlayerPrefs.GetFloat(SaveKey, 0.8f);
            float savedSFX = PlayerPrefs.GetFloat(SFXSaveKey, 0.8f);

            ApplyVolume(savedVolume);
            ApplySFXVolume(savedSFX);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void SetVolume(float sliderValue)
    {
        ApplyVolume(sliderValue);
        PlayerPrefs.SetFloat(SaveKey, sliderValue);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float sliderValue)
    {
        ApplySFXVolume(sliderValue);
        PlayerPrefs.SetFloat(SFXSaveKey, sliderValue);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float value)
    {
        float db = value > 0.0001f ? Mathf.Log10(value) * 20 : -80f;
        mixer.SetFloat(MixerKey, db);
    }

    private void ApplySFXVolume(float value)
    {
        float db = value > 0.0001f ? Mathf.Log10(value) * 20 : -80f;
        mixer.SetFloat(SFXMixerKey, db);
    }
    public void PlayButtonSound()
    {
        float volume = PlayerPrefs.GetFloat(SFXSaveKey, 0.8f);

        uiAudioSource.PlayOneShot(buttonSound, volume);
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    [System.Obsolete]
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ChangeMusic(scene.name);

        GameObject sliderObj = GameObject.FindGameObjectWithTag("VolumeSlider");

        if (sliderObj != null)
        {
            volumeSlider = sliderObj.GetComponent<Slider>();
            volumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SaveKey, 0.8f));

            volumeSlider.onValueChanged.RemoveListener(SetVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        GameObject sfxSliderObj = GameObject.FindGameObjectWithTag("SFXSlider");

        if (sfxSliderObj != null)
        {
            sfxSlider = sfxSliderObj.GetComponent<Slider>();
            sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SFXSaveKey, 0.8f));

            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
       
        Button[] buttons = FindObjectsByType<Button>(
    FindObjectsSortMode.None
);

        foreach (Button button in buttons)
        {
            button.onClick.RemoveListener(PlayButtonSound);
            button.onClick.AddListener(PlayButtonSound);
        }
    }

    private void ChangeMusic(string sceneName)
    {
        if (sceneName == "Menú" || sceneName == "Ajustes")
        {
            if (currentMusic != "Menu")
            {
                gameMusic.Stop();
                gameOverMusic.Stop();

                menuMusic.Play();
                currentMusic = "Menu";
            }
        }
        else if (sceneName == "SampleScene")
        {
            if (currentMusic != "Game")
            {
                menuMusic.Stop();
                gameOverMusic.Stop();

                gameMusic.Play();
                currentMusic = "Game";
            }
        }
    }

    public void PlayGameOverMusic()
    {
        gameMusic.Stop();

        gameOverMusic.Stop();
        gameOverMusic.time = 0f;
        gameOverMusic.Play();

        currentMusic = "GameOver";
    }

    public void ReiniciarMusicaJuego()
    {
        gameOverMusic.Stop();

        gameMusic.Stop();
        gameMusic.time = 0f;
        gameMusic.Play();

        currentMusic = "Game";
    }
 

}