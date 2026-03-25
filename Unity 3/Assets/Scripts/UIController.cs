using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UIController : MonoBehaviour
{
    [SerializeField] TMP_Text healthLabel;
    [SerializeField] InventoryPopup inventoryPopup;
    [SerializeField] SettingsPopup settingsPopup;
    [SerializeField] TMP_Text levelEnding;
    [SerializeField] Image taskPanel;
    [SerializeField] TMP_Text taskText;
    [SerializeField] DeviceTrigger goal;

    void OnEnable()
    {
        Messenger.AddListener(GameEvent.HEALTH_UPDATED, OnHealthUpdated);
        Messenger.AddListener(GameEvent.LEVEL_COMPLETE, OnLevelComplete);
        Messenger.AddListener(GameEvent.LEVEL_FAILED, OnLevelFailed);
    }

    void OnDisable()
    {
        Messenger.RemoveListener(GameEvent.HEALTH_UPDATED, OnHealthUpdated);
        Messenger.RemoveListener(GameEvent.LEVEL_COMPLETE, OnLevelComplete);
        Messenger.RemoveListener(GameEvent.LEVEL_FAILED, OnLevelFailed);
    }

    void Start()
    {
        OnHealthUpdated();

        levelEnding.gameObject.SetActive(false);
        inventoryPopup.gameObject.SetActive(false);
        settingsPopup.gameObject.SetActive(false);

        taskPanel.gameObject.SetActive(true);
        if(goal.requireKey && goal.requireEnemiesDefeated)
        {
            taskText.text = "Task: Get the key and defeat all enemies!";
        }
        
        if(goal.requireKey && !goal.requireEnemiesDefeated)
        {
            taskText.text = "Task: Get the key!";
        }
        
        if(goal.requireEnemiesDefeated && !goal.requireKey)
        {
            taskText.text = "Task: Defeat all enemies!";
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            bool isShowing = inventoryPopup.gameObject.activeSelf;
            inventoryPopup.gameObject.SetActive(!isShowing);
            inventoryPopup.Refresh();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool isShowing = settingsPopup.gameObject.activeSelf;
            settingsPopup.gameObject.SetActive(!isShowing);
            settingsPopup.SetSliders();
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        
        if (goal.requireKey && !goal.requireEnemiesDefeated && Managers.Inventory.GetItemCount("key") != 0)
        {
            taskPanel.color = new Color(0.2207763f, 1, 0, 0.3921569f);
        }

        if(goal.requireEnemiesDefeated && !goal.requireKey && enemies.Length == 0)
        {
            taskPanel.color = new Color(0.2207763f, 1, 0, 0.3921569f);
        }

        if(goal.requireKey && goal.requireEnemiesDefeated && Managers.Inventory.GetItemCount("key") != 0 && enemies.Length == 0)
        {
            taskPanel.color = new Color(0.2207763f, 1, 0, 0.3921569f);
        }
    }

    private void OnHealthUpdated()
    {
        string message = $"Health: {Managers.Player.health}/{Managers.Player.maxHealth}";
        healthLabel.text = message;
    }

    private void OnLevelFailed()
    {
        StartCoroutine(FailLevel());
    }

    private IEnumerator FailLevel()
    {
        levelEnding.gameObject.SetActive(true);
        levelEnding.text = "Level Failed";
        yield return new WaitForSeconds(2);
        Managers.Player.Respawn();
        Managers.Inventory.ClearInventory();
        Managers.Mission.RestartCurrent();
    }

    private void OnLevelComplete()
    {
        StartCoroutine(CompleteLevel());
    }

    private IEnumerator CompleteLevel()
    {
        levelEnding.gameObject.SetActive(true);
        levelEnding.text = "Level Complete!";
        yield return new WaitForSeconds(2);
        Managers.Mission.GoToNext();
    }
}
