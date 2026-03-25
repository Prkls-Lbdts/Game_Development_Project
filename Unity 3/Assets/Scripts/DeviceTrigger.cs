using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DeviceTrigger : MonoBehaviour
{
    [SerializeField] GameObject[] targets;

    public bool requireKey;
    public bool requireEnemiesDefeated;

    void OnTriggerEnter(Collider other)
    {
        if(other.GetComponent<PointClickMovement>())
        {
            other.GetComponent<DeviceOperator>().SetHasDeviceTrigger(true);
        }

        if (requireKey && Managers.Inventory.equippedItem != "key")
        {
            return;
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (requireEnemiesDefeated && enemies.Length > 0)
        {
            return;
        }

        foreach (GameObject target in targets)
        {
            target.SendMessage("Activate");
        }
    }


    void OnTriggerStay(Collider other)
    {
        if (requireKey && !requireEnemiesDefeated && Managers.Inventory.equippedItem != "key")
        {
            foreach (GameObject target in targets)
            {
                if (target.GetComponent<DoorOpenDevice>().GetOpen() == true)
                {
                    target.SendMessage("Deactivate");
                }
            }
        }

        if (requireKey && !requireEnemiesDefeated && Managers.Inventory.equippedItem == "key")
        {
            foreach (GameObject target in targets)
            {
                if(target.GetComponent<DoorOpenDevice>().GetOpen() == false)
                {
                    target.SendMessage("Activate");
                }
            }
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (requireEnemiesDefeated && !requireKey && enemies.Length > 0)
        {
            foreach (GameObject target in targets)
            {
                if (target.GetComponent<DoorOpenDevice>().GetOpen() == true)
                {
                    target.SendMessage("Deactivate");
                }
            }
        }

        if (requireEnemiesDefeated && !requireKey && enemies.Length == 0)
        {
            foreach (GameObject target in targets)
            {
                if(target.GetComponent<DoorOpenDevice>().GetOpen() == false)
                {
                    target.SendMessage("Activate");
                }
            }
        }

        if (requireEnemiesDefeated && requireKey)
        {
            if (Managers.Inventory.equippedItem == "key" && enemies.Length == 0)
            {
                foreach (GameObject target in targets)
                {
                    if(target.GetComponent<DoorOpenDevice>().GetOpen() == false)
                    {
                        target.SendMessage("Activate");
                    }
                }
            }
            else
            {
                foreach (GameObject target in targets)
                {
                    if (target.GetComponent<DoorOpenDevice>().GetOpen() == true)
                    {
                        target.SendMessage("Deactivate");
                    }
                }
            }
        }   
    }


    void OnTriggerExit(Collider other)
    {
        foreach (GameObject target in targets)
        {
            target.SendMessage("Deactivate");
        }

        if(other.GetComponent<PointClickMovement>())
        {
            other.GetComponent<DeviceOperator>().SetHasDeviceTrigger(false);
        }
    }
}
