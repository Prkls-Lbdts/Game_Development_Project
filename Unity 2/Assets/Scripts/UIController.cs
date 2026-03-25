using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIController : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] TMP_Text deathsCounter;
    [SerializeField] GameObject dropdownMenu;
    [SerializeField] GameObject winMessage;
    [SerializeField] GameObject winFlag;
    GameObject player;

    
    void Start()
    {
        player = GameObject.Find("Player");
        pauseMenu.SetActive(false);
        winMessage.SetActive(false);
    }

    void Update()
    {
        int deaths = player.GetComponent<PlatformerPlayer>().getDeaths();
        deathsCounter.text = deaths.ToString();

        if (Input.GetKeyDown(KeyCode.Escape))
        {   
            if(winMessage.activeSelf)
            {
                winMessage.SetActive(false);
                RestartGame();
                winFlag.GetComponent<SpriteRenderer>().color = new Color(1.0f, 0.0f, 0.01300144f, 1.0f);
            }
            else
            {
                pauseMenu.SetActive(!pauseMenu.activeSelf);
                if(Time.timeScale == 1.0f)
                {
                    Time.timeScale = 0.0f;
                }
                else
                {
                    Time.timeScale = 1.0f;
                }
            }
        }
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void RestartGame() 
    {
        player.transform.position = player.GetComponent<PlatformerPlayer>().respawnPoint;
        player.GetComponent<PlatformerPlayer>().restartDeaths();
        ResumeGame();
    }

    public void ChangeDifficulty(){
        string mode = dropdownMenu.GetComponent<TMP_Dropdown>().options[dropdownMenu.GetComponent<TMP_Dropdown>().value].text;
        MovingEnemy.SetSpeed(mode);
        Projectile.SetSpeed(mode);
    }
}
