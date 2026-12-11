using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class FlySpawner : MonoBehaviour
{
    public static FlySpawner spawner;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawner = this; 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void spawnFly(Vector2 pos, GameObject ob, Vector2 startpos)
    {
        StartCoroutine(Fly(pos, ob, startpos));
   
    }

    IEnumerator Fly(Vector2 pos, GameObject ob, Vector2 startpos)
    {
        yield return new WaitForSeconds(20f);
        ob.transform.position = pos;
        ob.SetActive(true);
        ob.GetComponent<FlyDeath>().startpos = startpos;
    }
}
