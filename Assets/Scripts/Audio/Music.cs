using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Music : MonoBehaviour
{
    public AudioClip musicClip;  // Аудиоклип для музыки
    public float delayInSeconds; // Задержка перед началом воспроизведения
    public Button muteButton;    // Кнопка для отключения музыки

    private AudioSource audioSource;
    private bool isMuted = false;
    private bool isMusicStarted = false;

    private const string MuteKey = "IsMuted";
    private const string VolumeKey = "MusicVolume";

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = musicClip;
        audioSource.loop = true;
    }

    private void Start()
    {
        // Загрузка сохраненных настроек музыки
        LoadMusicSettings();

        // Установка обработчика для кнопки отключения музыки
        muteButton.onClick.AddListener(ToggleMute);
    }

    private void Update()
    {
        // Проверка нажатия клавиши Enter и задержки перед воспроизведением музыки
        if (Input.GetKeyDown(KeyCode.Return) && !isMusicStarted)
        {
            Invoke("PlayMusicWithDelay", delayInSeconds);
            isMusicStarted = true;
        }
    }

    private void PlayMusicWithDelay()
    {
        Time.timeScale = 0.8f; // Установка масштаба времени 

        audioSource.Play();
    }

    private void ToggleMute()
    {
        isMuted = !isMuted;
        audioSource.mute = isMuted;

        // Сохранение настроек музыки
        SaveMusicSettings();
    }

    private void SaveMusicSettings()
    {
        PlayerPrefs.SetInt(MuteKey, isMuted ? 1 : 0);
        PlayerPrefs.SetFloat(VolumeKey, audioSource.volume);
        PlayerPrefs.Save();
    }

    private void LoadMusicSettings()
    {
        if (PlayerPrefs.HasKey(MuteKey))
        {
            isMuted = PlayerPrefs.GetInt(MuteKey) == 1;
            audioSource.mute = isMuted;
        }

        if (PlayerPrefs.HasKey(VolumeKey))
        {
            float volume = PlayerPrefs.GetFloat(VolumeKey);
            audioSource.volume = volume;
        }
    }
}