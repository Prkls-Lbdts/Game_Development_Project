using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class ReactiveTarget : MonoBehaviour
{
    [SerializeField] FOV FovBox;
    public int health = 3;

    public void ReactToHit()
    {
        health -= 1;
        StartCoroutine(GetHurt());
        if (health < 1)
        {
            WanderingAI behavior = GetComponent<WanderingAI>();
            FastEnemy fastBehavior = GetComponent<FastEnemy>();
            if (behavior != null)
            {
                behavior.SetAlive(false);
            }
            if (fastBehavior != null)
            {
                fastBehavior.SetAlive(false);
            }
            StartCoroutine(Die());
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private IEnumerator Die()
    {
        this.transform.Rotate(-75, 0, 0);

        if(FovBox != null)
        {
        FovBox.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(1.5f);
        Destroy(this.gameObject);
    }

    private IEnumerator GetHurt()
    {
        Renderer objectRenderer = GetComponent<Renderer>();
        objectRenderer.material.color = Color.red;
        yield return new WaitForSeconds(.1f);
        objectRenderer.material.color = Color.white;
    }
}
