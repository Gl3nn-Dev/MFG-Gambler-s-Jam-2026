using System;
using System.Collections;
using UnityEngine;

public class balooon : MonoBehaviour
{
    public float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
        if(timer < 0) transform.position = new Vector3(transform.position.x, transform.position.y + (4 * Time.deltaTime * Mathf.Abs(timer) * 2), transform.position.z);
    }

    IEnumerator wait(float s)
    {
        yield return new WaitForSeconds(s);
    }
}
