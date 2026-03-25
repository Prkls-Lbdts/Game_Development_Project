using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{

    public float radius = 5.0f;
    public float angle = 180.0f;
    bool canShoot = true;
    private GameObject player;
    private Animator anim;
    [SerializeField] GameObject projectilePrefab;
    private GameObject projectile;

    void Start()
    {
        player = GameObject.Find("Player");
        anim = GetComponent<Animator>();
    }

    void Update()
    {   
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if (distanceToPlayer <= radius)
        {
            Vector3 directionToPlayer = (player.transform.position -  new Vector3(transform.position.x, transform.position.y-0.5f, transform.position.z)).normalized;
            float angleToPlayer = Vector3.Angle(transform.up, directionToPlayer);

            if (angleToPlayer <= angle/2)
            {
                anim.SetBool("OnSight", true);
                if (Vector3.Angle(transform.right, directionToPlayer) <= 90)
                {
                    transform.localScale = new Vector3(1.5f, 1.5f, 1.0f);
                }
                else
                {
                    transform.localScale = new Vector3(-1.5f, 1.5f, 1.0f);
                }

                if (canShoot)
                {
                    StartCoroutine(changeShootState());
                    projectile = Instantiate(projectilePrefab);
                
                    if (Vector3.Angle(transform.right, directionToPlayer) <= 90)
                    {
                        projectile.transform.position = transform.position + new Vector3(0.35f, 0.0f, 0.0f);

                    }
                    else
                    {
                        projectile.transform.position = transform.position + new Vector3(-0.35f, 0.0f, 0.0f);
                    }
                }
            }else
            {
                anim.SetBool("OnSight", false);
            }
        }else
        {
            anim.SetBool("OnSight", false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlatformerPlayer>())
        {   
            PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
            StartCoroutine(player.Die());
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position - new Vector3(0.0f, 0.5f, 0.0f), radius);
    }

    IEnumerator changeShootState()
    {
        canShoot = false;
        yield return new WaitForSeconds(1.5f);
        canShoot = true;
    }
}
