using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    // to start the game via switch scenes
    public void PlayGame()
    {
        GameAudio.PlaySfx(GameSound.Click);
        SceneManager.LoadScene("_Scene_0");
    }

    // to exit the game
    public void QuitGame()
    {
        Debug.Log("I QUIT I SWEAR");
        Application.Quit();
    }

    public void Options()
    {
        GameAudio.PlaySfx(GameSound.Click);
        SceneManager.LoadScene("Options");
    }

    public void CloseOptions()
    {
        GameAudio.PlaySfx(GameSound.Click);
        PlayerPrefs.Save();
        SceneManager.LoadScene("TitleScreen");
    }

    public void FullScreen(bool isFull)
    {
        GameAudio.PlaySfx(GameSound.Click);
        Screen.fullScreen = isFull;
    }

    public void SetVolume(float v)
    {
        GameAudio.SetVolume(GameAudio.MasterVolume, v);
    }
    public void SetVolumeMusic(float v)
    {
        GameAudio.SetVolume(GameAudio.MusicVolume, v);
    }
    public void SetVolumeSFX(float v)
    {
        GameAudio.SetVolume(GameAudio.SfxVolume, v);
    }

    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;

    void Start()
    {
        masterVolumeSlider?.SetValueWithoutNotify(GameAudio.GetVolume(GameAudio.MasterVolume));
        musicVolumeSlider?.SetValueWithoutNotify(GameAudio.GetVolume(GameAudio.MusicVolume));
        sfxVolumeSlider?.SetValueWithoutNotify(GameAudio.GetVolume(GameAudio.SfxVolume));
    }

}
