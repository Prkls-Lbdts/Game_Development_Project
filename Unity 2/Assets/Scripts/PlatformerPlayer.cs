using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlatformerPlayer : MonoBehaviour
{
    public float speed = 4.5f;
    private Rigidbody2D body;
    private Animator anim;
    private BoxCollider2D box;
    public float jumpForce = 12.0f;
    public Vector3 respawnPoint;
    private bool onSpikes = false;

    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        box = GetComponent<BoxCollider2D>();
        respawnPoint = transform.position;
        PlayerPrefs.SetInt("deaths", 0);
    }

    void Update()
    {
        float deltaX = Input.GetAxis("Horizontal") * speed;
        Vector2 movement = new Vector2(deltaX, body.velocity.y);
        body.velocity = movement;

        Vector3 max = box.bounds.max;
        Vector3 min = box.bounds.min;
        Vector2 corner1 = new Vector2(max.x - .01f, (min.y - .1f));
        Vector2 corner2 = new Vector2(min.x + .01f, (min.y - .2f));
        Collider2D hit = Physics2D.OverlapArea(corner1, corner2);

        bool grounded = false;

        if (hit != null)
        {
            grounded = true;
        }

        body.gravityScale = (grounded && Mathf.Approximately(deltaX, 0)) ? 0 : 1;

        if (grounded && Input.GetKeyDown(KeyCode.Space) && !hit.GetComponent<Trampoline>())
        {
            body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        if (grounded && Input.GetKeyDown(KeyCode.S) && !hit.GetComponent<BlockDownMovement>())
        {
            Physics2D.IgnoreCollision(hit.GetComponent<Collider2D>(), GetComponent<Collider2D>(), true);
            body.AddForce(Vector2.down * jumpForce/4, ForceMode2D.Impulse);
            StartCoroutine(EnableCollision(hit));
        }

        MovingPlatform platform = null;
        Trampoline trampoline = null;
        Spikes spikes = null;

        if (hit != null)
        {
            platform = hit.GetComponent<MovingPlatform>();
            trampoline = hit.GetComponent<Trampoline>();
            spikes = hit.GetComponent<Spikes>();
        }

        if (platform != null)
        {
            transform.parent = platform.transform;
        }
        else
        {
            transform.parent = null;
        }

        if (trampoline != null)
        {   
            body.velocity = new Vector2(body.velocity.x, trampoline.bounceForce);
        }

        if (spikes != null)
        {      
            if(!onSpikes)
            {
                StartCoroutine(Die(0.05f));
            }
        }

        anim.SetFloat("speed", Mathf.Abs(deltaX));

        Vector3 pScale = Vector3.one;
        if (platform != null)
        {
            pScale = platform.transform.localScale;
        }

        if (!Mathf.Approximately(deltaX, 0))
        {
            transform.localScale = new Vector3(Mathf.Sign(deltaX) / pScale.x, 1 / pScale.y, 1);
        }

        if (transform.position.y < -15)
        {   
            transform.position = respawnPoint;
            PlayerPrefs.SetInt("deaths", PlayerPrefs.GetInt("deaths") + 1);
        }

    }

    public IEnumerator EnableCollision(Collider2D collider)
    {
        yield return new WaitForSeconds(0.7f);
        Physics2D.IgnoreCollision(collider, GetComponent<BoxCollider2D>(), false);
    }

    public IEnumerator Die(float delay = 0.0f)
    {   
        if (delay > 0)
        {
            onSpikes = true;
        }

        yield return new WaitForSeconds(delay);
        transform.position = respawnPoint;
        onSpikes = false;
        PlayerPrefs.SetInt("deaths", PlayerPrefs.GetInt("deaths") + 1);
    }

    public int getDeaths() 
    {
        return PlayerPrefs.GetInt("deaths");
    }

    public void restartDeaths()
    {
        PlayerPrefs.SetInt("deaths", 0);
    }
}


