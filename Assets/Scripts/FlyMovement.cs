using System.Collections;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class FlyMovement : Movement
{
    private Vector3 center;
    [SerializeField] float radius;
    [SerializeField] float pauseMin;
    [SerializeField] float pauseMax;

    [SerializeField] float duration;
    protected float timer;

    protected Vector2 point; 
    protected float t;
    private Vector2 startpos;
    private bool moving;

    public bool grabbed;

    

    void Start()
    {
        center = transform.position;
        point = transform.position;
        startpos = point;
        timer = Random.Range(pauseMin, pauseMax);

    }

    
    void FixedUpdate()
    {
        if(grabbed) return;

        if (moving)
        {
            t += Time.fixedDeltaTime / duration;
            transform.position = Vector2.Lerp(startpos, point, Mathf.SmoothStep(0f, 1f, t));

            if(t >= 1)
            {
                moving = false;
                timer = Random.Range(pauseMin, pauseMax);
            }

        }
        else
        {
            timer -= Time.fixedDeltaTime;
            if(timer <= 0)
            {
                
                startpos = transform.position;
                int counter = 0;
                while (Vector2.Distance(startpos, point) <= (radius/5) && counter < 8)
                {
                   point = (Vector2)center + Random.insideUnitCircle * radius;
                   counter++;
                }
                
                Vector2 dir = (point - (Vector2)transform.position).normalized;
                int facing = dir.x >= 0 ? 1 : -1;
                transform.localScale = new Vector3(facing, 1, 1);

                t = 0;
                moving = true;
            }
        }
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center, radius);
    }

    public void GetGrabbed()
    {
        StartCoroutine(GrabbedCoroutine());
    }

    IEnumerator GrabbedCoroutine()
    {
        grabbed = true;
        yield return new WaitForSeconds(1.5f);
        grabbed = false;
    }
}
