using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class FOV : MonoBehaviour
{
    public WanderingAI enemyAI;
    private Transform playerTransform;

    private float maxDistance = 5.0f;

    [SerializeField] GameObject fireballPrefab;
    private GameObject fireball;

    void Start()
    {
        PointClickMovement player = FindObjectOfType<PointClickMovement>();
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PointClickMovement>() && playerTransform != null)
        {
            if (HasLineOfSight())
            {
                RotateTowardsPlayer();

                if (fireball == null)
                {
                    fireball = Instantiate(fireballPrefab);
                    fireball.transform.position = enemyAI.transform.TransformPoint(Vector3.forward * 1.5f);
                    fireball.transform.rotation = enemyAI.transform.rotation;
                }
            }
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<PointClickMovement>() && playerTransform != null)
        {
            if (HasLineOfSight())
            {
                RotateTowardsPlayer();

                if (fireball == null)
                {
                    fireball = Instantiate(fireballPrefab);
                    fireball.transform.position = enemyAI.transform.TransformPoint(Vector3.forward * 1.5f);
                    fireball.transform.rotation = enemyAI.transform.rotation;
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PointClickMovement>())
        {
            enemyAI.SetTooClose(false);
        }
    }

    bool HasLineOfSight()
    {
        Vector3 directionToPlayer = playerTransform.position - enemyAI.transform.position;
        Ray ray = new Ray(enemyAI.transform.position, directionToPlayer);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.GetComponent<PointClickMovement>() != null)
            {
                if (hit.distance < maxDistance)
                {
                    enemyAI.SetTooClose(true);
                }
                else
                {
                    enemyAI.SetTooClose(false);
                }
                return true;
            }
        }

        return false;
    }

    void RotateTowardsPlayer()
    {
        Vector3 direction = playerTransform.position - enemyAI.transform.position;
        direction.y = 0;
        Quaternion lookRotation = Quaternion.LookRotation(direction);

        enemyAI.transform.rotation = lookRotation;
    }
}