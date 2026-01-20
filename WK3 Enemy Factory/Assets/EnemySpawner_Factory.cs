using UnityEngine;

public class EnemySpawner_Factory : MonoBehaviour
{
    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private Transform spawnPoint;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        { 
            enemyFactory.CreateEnemy(EnemyType.Blue, spawnPoint.position, spawnPoint.rotation);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            enemyFactory.CreateEnemy(EnemyType.Orange, spawnPoint.position, spawnPoint.rotation);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) 
        {
            enemyFactory.CreateEnemy(EnemyType.Brown, spawnPoint.position, spawnPoint.rotation);
        }
    }
}
