using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    Rigidbody2D body;
    GameObject player;
    static float speed = 6.0f;


    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
        body.AddForce((player.transform.position - transform.position).normalized * speed, ForceMode2D.Impulse);
        StartCoroutine(DestroyProjectile());
    }

    void Update()
    {
    }   

    IEnumerator DestroyProjectile()
    {
        yield return new WaitForSeconds(2.0f);
        Destroy(this.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlatformerPlayer>())
        {   
            PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
            StartCoroutine(player.Die());
            DestroyProjectile();
        }
    }

    public static void SetSpeed(string mode){
        if (mode == "Medium") 
        {
            speed =6;
        } 
        else if (mode == "Hard") 
        {
            speed = 9;
        }
        else if (mode == "Easy") 
        {
            speed =3;
        }
    }
}
