using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Layers
{
    public List<GameObject> objects;
    public float distance = 10;
}

public class Backgroundscript : MonoBehaviour
{
    public List<Layers> layers;

    private Transform cam;
    private Vector3 lastCamPos;

    void Start()
    {
        if (cam == null) cam = Camera.main.transform;
        lastCamPos = cam.position;
    }

    void LateUpdate()
    {
        Vector3 move = cam.position - lastCamPos;
        lastCamPos = cam.position;

        for (int i = 0; i < layers.Count; i++)
        {
            for (int j = 0; j < layers[i].objects.Count; j++)
            {
                layers[i].objects[j].transform.position += move * (1f - 1f / layers[i].distance);
            }
        }
    }
}
