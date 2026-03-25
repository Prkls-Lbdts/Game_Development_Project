using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    private GameObject enemy;

    [SerializeField] GameObject fastEnemyPrefab;
    private GameObject fastEnemy;

    [SerializeField] GameObject tankEnemyPrefab;
    private GameObject tankEnemy;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Managers.Mission.curLevel == 1)
        {
            if (enemy == null)
            {
                enemy = Instantiate(enemyPrefab);
                enemy.transform.position = new Vector3(-20, 1, 0);
                float angle = Random.Range(0, 360);
                enemy.transform.Rotate(0, angle, 0);
            }

            if (fastEnemy == null)
            {
                fastEnemy = Instantiate(fastEnemyPrefab);
                fastEnemy.transform.position = new Vector3(15.63f, 1, 12.99f);
                float angle = Random.Range(0, 360);
                fastEnemy.transform.Rotate(0, angle, 0);
            }

            if (tankEnemy == null)
            {
                tankEnemy = Instantiate(tankEnemyPrefab);
                tankEnemy.transform.position = new Vector3(8.55f, 1, 21.33f);
                float angle = Random.Range(0, 360);
                tankEnemy.transform.Rotate(0, angle, 0);
            }
        }
        
    }
}
