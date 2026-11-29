using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameSound
{
    Click,
    Cast,
    Absorb,
    Explosion,
    EnemyDeath
}

public class GameAudio : MonoBehaviour
{
    private const string AudioPath = "GameAudio/";
    public const string MasterVolume = "MasterVolume";
    public const string MusicVolume = "MusicVolume";
    public const string SfxVolume = "SFXVolume";

    private static GameAudio instance;
    private readonly Dictionary<GameSound, AudioClip> clips = new Dictionary<GameSound, AudioClip>();
    private AudioSource musicSource;
    private AudioSource effectsSource;

    public static float SfxVolumeLevel => GetVolume(MasterVolume) * GetVolume(SfxVolume);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (instance != null) return;

        var audioObject = new GameObject(nameof(GameAudio));
        DontDestroyOnLoad(audioObject);
        instance = audioObject.AddComponent<GameAudio>();
        instance.Initialize();
    }

    private void Initialize()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        effectsSource = gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        effectsSource.playOnAwake = false;

        // Load music
        musicSource.loop = true;
        musicSource.clip = LoadClip("Music");

        // Load sound effects from resoruces folder
        foreach (GameSound sound in Enum.GetValues(typeof(GameSound)))
            clips.Add(sound, LoadClip(sound.ToString()));

        ApplyVolume();
        if (musicSource.clip != null)
            musicSource.Play();
    }

    private static AudioClip LoadClip(string name)
    {
        string path = AudioPath + name;
        AudioClip clip = Resources.Load<AudioClip>(path);
        if (clip == null)
            Debug.LogWarning($"Missing audio clip: {path}");
        return clip;
    }

    public static void SetVolume(string preference, float volume)
    {
        PlayerPrefs.SetFloat(preference, Mathf.Clamp01(volume));
        instance?.ApplyVolume();
    }

    public static float GetVolume(string preference)
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(preference, 1f));
    }

    private void ApplyVolume()
    {
        float master = GetVolume(MasterVolume);
        musicSource.volume = master * GetVolume(MusicVolume);
        effectsSource.volume = SfxVolumeLevel;
    }

    public static void PlaySfx(GameSound sound)
    {
        if (instance != null && instance.clips.TryGetValue(sound, out AudioClip clip) && clip != null)
            instance.effectsSource.PlayOneShot(clip);
    }
}
