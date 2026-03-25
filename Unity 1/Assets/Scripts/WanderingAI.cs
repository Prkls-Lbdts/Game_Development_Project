using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WanderingAI : MonoBehaviour
{
    public float speed = 3.0f;
    public float obstacleRange = 5.0f;

    private float stopRange = 5.0f;
    private bool isAlive;

    [SerializeField] GameObject fireballPrefab;
    private GameObject fireball;

    // Start is called before the first frame update
    void Start()
    {
        isAlive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (isAlive)
        {      
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.SphereCast(ray, 0.75f, out hit))
            {   
                GameObject hitObject = hit.transform.gameObject;
                if (hitObject.GetComponent<PlayerCharacter>())
                { 
                    if (fireball == null)
                    {
                        fireball = Instantiate(fireballPrefab);
                        fireball.transform.position = transform.TransformPoint(Vector3.forward * 1.5f);
                        fireball.transform.rotation = transform.rotation;
                    }
                }

                if (hit.distance < obstacleRange && !hitObject.GetComponent<PlayerCharacter>() && !hitObject.GetComponent<Fireball>())
                {
                    float angle = Random.Range(-110, 110);
                    transform.Rotate(0, angle, 0);
                }
                else if (hit.distance <= stopRange && (hitObject.GetComponent<PlayerCharacter>() || hitObject.GetComponent<Fireball>()))
                {
                    transform.Translate(0, 0, 0);
                }
                else
                {
                    transform.Translate(0, 0, speed * Time.deltaTime);
                }

            }
        }
    }

    public void SetAlive(bool alive)
    {
        isAlive = alive;
    }
}
