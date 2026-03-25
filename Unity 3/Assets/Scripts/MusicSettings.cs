using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicSettings : MonoBehaviour
{
    void Update()
    {
        GetComponent<AudioSource>().volume = Managers.Audio.musicVolume;
        GetComponent<AudioSource>().mute = Managers.Audio.musicMute;
    }
}
