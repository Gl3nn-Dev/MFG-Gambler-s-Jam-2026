using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    public GameObject spawnedObject;
    public int amount;
    public float spawnRadius;

    void Awake()
    {
        for(int i = 0; i < amount; i++)
        {
            Vector2 spawnLoc = new Vector2(Random.Range(-spawnRadius, spawnRadius), Random.Range(-spawnRadius, spawnRadius));
            Instantiate(spawnedObject, (Vector2)transform.position + spawnLoc, Quaternion.identity);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
