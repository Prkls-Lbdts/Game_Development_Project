using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ReactiveTarget : MonoBehaviour
{
    public int health = 100;
    int damage = 20;

    public void ReactToHit()
    {   
        health -= damage;

        if(health <= 0){
            WanderingAI behavior = GetComponent<WanderingAI>();
            if (behavior != null)
            {
                behavior.SetAlive(false);
            }
            StartCoroutine(Die());
        }
    }
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator Die()
    {
        this.transform.Rotate(-75, 0, 0);
        if(this.transform.Find("FOV")){
            Destroy(this.transform.GetChild(0).gameObject);
        }
        yield return new WaitForSeconds(1.5f);
        Destroy(this.gameObject);
    }
}
