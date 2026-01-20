using System;
using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    [Serializable] // allows nested class to show in unity inspector
    public class EnemyPrefabEntry
    {
        public EnemyType type;
        public GameObject prefab;
    }

    [SerializeField] private EnemyPrefabEntry[] prefabEntries;

    public GameObject CreateEnemy(EnemyType type, Vector3 pos, Quaternion rot)
    {
        GameObject prefab = GetPrefab(type);
        return Instantiate(prefab, pos, rot);
    }
  
    public GameObject GetPrefab(EnemyType type) //looks up prefab for a given time
    {
        for (int i = 0; i< prefabEntries.Length; i++) //iterate thru entries
        {
            if(prefabEntries[i].type == type) // checks if this entry matches
            {
                return prefabEntries[i].prefab; // returns matching prefab
            }
        }
        return null;
    }
}
