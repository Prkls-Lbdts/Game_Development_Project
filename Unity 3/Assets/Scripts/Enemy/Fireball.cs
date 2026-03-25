using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 10.0f;
    public int damage = 6;
    
    void Start()
    {

    }

    void Update()
    {
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        PointClickMovement player = other.GetComponent<PointClickMovement>();
        Shield shield = other.GetComponent<Shield>();

        if (shield != null)
        {
            shield.PlaySoundEffect();
            Destroy(this.gameObject);
        }

        if (player != null)
        {
            Managers.Player.ChangeHealth(-damage);
        }

        Destroy(this.gameObject);
    }
}
