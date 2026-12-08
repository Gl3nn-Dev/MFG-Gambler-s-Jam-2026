using System.Collections.Generic;
using UnityEngine;

public class ColorRandomiser : MonoBehaviour
{
    public List<GameObject> objects;
    public float intensity = 1;

    void Start()
    {
        foreach(var o in objects)
        {
            SpriteRenderer sr = o.GetComponent<SpriteRenderer>();

            float r = 1f - Random.Range(0f, 0.1f * intensity);
            float g = 1f - Random.Range(0f, 0.1f * intensity);
            float b = 1f - Random.Range(0f, 0.1f * intensity);

            sr.color = new Color(r, g, b);
        }
    }
}
