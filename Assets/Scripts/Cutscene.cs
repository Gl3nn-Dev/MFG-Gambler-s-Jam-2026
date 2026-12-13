using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
    public Camera c;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    { 
        StartCoroutine(wait(1));
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator CameraCutscene(Vector3 endPos, float duration, float zoomOutAmount)
{
    
    Camera cam = c;
    float t = 0f;
    Vector3 startPos = cam.transform.position;
    float startSize = cam.orthographicSize;

    t = 0f;
    while (t < 1f)
    {
        t += Time.deltaTime / duration;
        float eased = Mathf.SmoothStep(0f, 1f, t);   // slow, fast, slow

        cam.transform.position = Vector3.Lerp(startPos, endPos, eased);

        float zoom = Mathf.Sin(eased * Mathf.PI);    // 0, then 1 in the middle, then 0
        cam.orthographicSize = startSize + zoom * zoomOutAmount;

        yield return null;
    }

    cam.transform.position = endPos;
    cam.orthographicSize = startSize;
}

    IEnumerator wait(float s)
    {
        yield return new WaitForSeconds(s);

        yield return StartCoroutine(CameraCutscene(new Vector3(8, 10, -15), 3f, 0f));

        Camera cam = c;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 2;

            float eased = Mathf.SmoothStep(0f, 1f, t);

            cam.orthographicSize = Mathf.Lerp(4.5f, 19.5f, eased);

            yield return null;
        }
        cam.orthographicSize = 20;
        
        yield return StartCoroutine(CameraCutscene(new Vector3(13, 750, -15), 15f, 15f));

        yield return new WaitForSeconds(2);

        MenuManager.menuManager.Game();
    }
}
