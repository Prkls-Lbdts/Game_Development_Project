using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{

    public float radius = 30.0f;
    public float angle = 90.0f;
    private GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

        if(distanceToPlayer <= radius){
            Vector3 directionToPlayer = (player.transform.position - transform.position).normalized;
            float angleBetweenEnemyAndPlayer = Vector3.Angle(transform.forward, directionToPlayer);

            if(angleBetweenEnemyAndPlayer < angle/2){
                RaycastHit hit;
                if(Physics.Raycast(transform.position, directionToPlayer, out hit, radius)){
                    if(hit.transform.gameObject.GetComponent<PlayerCharacter>()){
                        Vector3 targetPosition = new Vector3(player.transform.position.x, 1, player.transform.position.z);
                        transform.LookAt(targetPosition);
                    }
                }
            }
        }
    }
}
