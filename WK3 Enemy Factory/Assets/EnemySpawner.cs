using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject BluePrefab;
    public GameObject OrangePrefab;
    public GameObject BrownPrefab;

    public Transform spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1)) { SpawnEnemy("Blue"); }
        if (Input.GetKeyDown(KeyCode.Alpha2)) { SpawnEnemy("Orange"); }
        if (Input.GetKeyDown(KeyCode.Alpha3)) { SpawnEnemy("Brown"); }

    }

    // creates enemy based on identifier
    private void SpawnEnemy(string Type)
    {
        //prepares variable to hold what to instantiate
        GameObject prefabToSpawn = null;
        switch (Type)
        {
            case "Blue":
                prefabToSpawn = BluePrefab;
                break;
            case "Orange":
                prefabToSpawn = OrangePrefab;
                break;
            case "Brown":
                prefabToSpawn = BrownPrefab;
                break;
            default:
                Debug.Log("no monster" + Type);
                break;
        }
        if (prefabToSpawn == null) { return; }
        Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
    }
}
