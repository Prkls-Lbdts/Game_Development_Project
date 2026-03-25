using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectSettings : MonoBehaviour
{
    void Update()
    {
        GetComponent<AudioSource>().volume = Managers.Audio.soundEffectsVolume;
        GetComponent<AudioSource>().mute = Managers.Audio.soundEffectsMute;
    }
}
