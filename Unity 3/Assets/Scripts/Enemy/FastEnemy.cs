using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FastEnemy : MonoBehaviour
{
    public float speed = 8.0f;
    public float obstacleRange = 1.0f;
    public int damage = 3;
    private bool isAlive;

    void Start()
    {
        isAlive = true;
    }

    void Update()
    {
        if (isAlive)
        {      
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.SphereCast(ray, 0.75f, out hit))
            {   
                GameObject hitObject = hit.transform.gameObject;
                if (hit.distance < obstacleRange && !hitObject.GetComponent<PointClickMovement>())
                {
                    float angle = Random.Range(-110, 110);
                    transform.Rotate(0, angle, 0);
                }
                else
                {
                    transform.Translate(0, 0, speed * Time.deltaTime);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        PointClickMovement player = other.GetComponent<PointClickMovement>();
        Shield shield = other.GetComponent<Shield>();

        if (shield != null)
        {
            transform.Rotate(0, 180, 0);
        }
        
        if (player != null)
        {
            Managers.Player.ChangeHealth(-damage);
        }
    }

    public void SetAlive(bool alive)
    {
        isAlive = alive;
    }
}
