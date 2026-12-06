using UnityEditor;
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
    bool moving;

    void Start()
    {
        center = transform.position;
        point = transform.position;
        startpos = point;
        timer = Random.Range(pauseMin, pauseMax);

    }

    
    void FixedUpdate()
    {
        if (moving)
        {
            t += Time.fixedDeltaTime / duration;
            transform.position = Vector2.Lerp(startpos, point, t);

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
                point = (Vector2)center + Random.insideUnitCircle * radius;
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
}
