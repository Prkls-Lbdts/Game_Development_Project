using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15.0f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        ReactiveTarget enemy = other.GetComponent<ReactiveTarget>();
        if (enemy != null)
        {
            enemy.ReactToHit();
        }
        Destroy(this.gameObject);
    }
}
