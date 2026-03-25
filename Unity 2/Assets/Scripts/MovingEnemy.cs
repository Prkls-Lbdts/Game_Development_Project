using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingEnemy : MonoBehaviour
{
    public Vector3 finishPos = Vector3.zero;
    static public float speed = 0.5f;

    public Vector3 startPos;
    private float trackPercent = 0;
    private int direction = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlatformerPlayer>())
        {   
            PlatformerPlayer player = other.GetComponent<PlatformerPlayer>();
            StartCoroutine(player.Die());
        }
    }

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        trackPercent += direction * speed * Time.deltaTime;
        float x = (finishPos.x - startPos.x) * trackPercent + startPos.x;
        float y = (finishPos.y - startPos.y) * trackPercent + startPos.y;
        transform.position = new Vector3(x, y, startPos.z);

        if (((direction == 1) && (trackPercent > .9f)) || ((direction == -1) && (trackPercent < .1f)))
        {
            direction *= -1;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, finishPos);
    }

    public static void SetSpeed(string mode)
    {
        if (mode == "Medium") 
        {
            speed = 0.5f;
        } 
        else if (mode == "Hard") 
        {
            speed = 0.7f;
        }
        else if (mode == "Easy") 
        {
            speed = 0.3f;
        }
    }
}
