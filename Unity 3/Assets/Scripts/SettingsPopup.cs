using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPopup : MonoBehaviour
{
    [SerializeField] Slider musicVolume;
    [SerializeField] Slider soundEffectsVolume;

    public void SetSliders()
    {
        musicVolume.value = Managers.Audio.musicVolume;
        soundEffectsVolume.value = Managers.Audio.soundEffectsVolume;
    }

    public void OnMusicToggle()
    {
        Managers.Audio.musicMute = !Managers.Audio.musicMute;
    }

    public void OnMusicVolumeChange()
    {
        Managers.Audio.musicVolume = musicVolume.value;
    }

    public void OnSoundEffectsToggle()
    {   
        Managers.Audio.soundEffectsMute = !Managers.Audio.soundEffectsMute;
    }

    public void OnSoundEffectsVolumeChange()
    {
        Managers.Audio.soundEffectsVolume = soundEffectsVolume.value;
    }
}