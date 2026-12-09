using System.Collections.Generic;
using UnityEngine;

public class SpawnerFlying : MonoBehaviour
{
    public List<GameObject> objects;
    public float spawnSpeed = 2;
    public float randSpeed = 0.2f;
    public Vector2 randomSpawnArea;

    private float timer;

    void Start()
    {
        SetTimer();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        
        if(timer <= 0)
        {
            Instantiate(objects[Random.Range(0, objects.Count)], (Vector2)transform.position + RandomPoint(), Quaternion.identity);
            SetTimer();
        } 
    }

    void SetTimer()
    {
        timer = spawnSpeed + Random.Range(-randSpeed, randSpeed);
    }

    Vector2 RandomPoint()
    {
        return new Vector2(Random.Range(0, randomSpawnArea.x), Random.Range(0, randomSpawnArea.y));
    }

}
