using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class WinningFlag : MonoBehaviour
{
    [SerializeField] GameObject winMessage;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlatformerPlayer>())
        {   
            GameObject flag = transform.Find("Square").gameObject;
            SpriteRenderer sr = flag.GetComponent<SpriteRenderer>();
            sr.color = new Color(0.0942f, 0.7509f, 0.0892f);

            StartCoroutine(Win());
        }
    }

    IEnumerator Win(){
        yield return new WaitForSeconds(0.2f);
        Time.timeScale = 0;
        winMessage.SetActive(true);
    }
}
