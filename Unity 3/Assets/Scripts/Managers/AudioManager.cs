using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour, IGameManager
{
    public ManagerStatus status { get; private set; }

    public float musicVolume { get; set; } = 0.5f;
    public bool musicMute { get; set; } = false;

    public float soundEffectsVolume { get; set; } = 1.0f;
    public bool soundEffectsMute { get; set; } = false;

    public void Startup()
    {
        Debug.Log("Inventory manager starting...");
        status = ManagerStatus.Started;
    }
}
