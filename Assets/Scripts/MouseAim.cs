using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class MouseAim : MonoBehaviour
{
    public static MouseAim aim;

    public Transform frog;
    public Transform aimPoint;
    public LineRenderer tongue;

    public float radius;
    public LayerMask allLayers;
    public float power;
    public float tongueSpeed = 6f;

    Vector2 shootpoint;
    bool hasTarget;
    bool isShooting = false;
    Vector2 frogPosition;

    GameObject hitObject;
    public float pullForce = 40f;
    public float arriveDistance = 0.5f;
    public float boostForce = 8f;
    public float maxPullTime = 2f;

    public bool isPulling;

    void Start()
    {
        aim = this;
    }


    void Update()
    {
        if(isShooting) return;

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        frogPosition = frog.position;

        Vector2 offset = mousePosition - frogPosition;
        offset = Vector2.ClampMagnitude(offset, radius);

        aimPoint.position = frogPosition + offset;
        hasTarget = false;
        float closestDistance = Mathf.Infinity;

        Collider2D[] hit = Physics2D.OverlapCircleAll(aimPoint.position, 0.3f, allLayers);

        for(int i = 0; i < hit.Length; i++)
        {
            if (hit[i].CompareTag("Grabbable"))
            {
                float distance = Vector2.Distance(aimPoint.position, hit[i].transform.position);

                if(distance < closestDistance)
                {
                    closestDistance = distance;
                    shootpoint = hit[i].transform.position;
                    hasTarget = true;
                    hitObject = hit[i].gameObject;
                    break;
                }

            }

        }

        if (Input.GetKey(KeyCode.Mouse0))
        {
            power += Time.deltaTime * 7;
        }


        if (Input.GetKeyUp(KeyCode.Mouse0))
        {
            Vector2 target = hasTarget ? shootpoint : (Vector2)aimPoint.position;
            StartCoroutine(tongueRoutine(target, hasTarget));
            
        }
        
    }

    IEnumerator tongueRoutine(Vector2 target, bool hit)
    {
        isShooting = true;
        tongue.enabled = true;


        // extend
        float t = 0;
        while(t < 1f)
        {
            t += Time.deltaTime * tongueSpeed;
            Vector2 start = frog.position;
            tongue.SetPosition(0, start);
            tongue.SetPosition(1, Vector2.Lerp(start, target, t));
            yield return null;
        }

        if (hit)
        {
            isPulling = true;
            Rigidbody2D rb = frog.GetComponent<Rigidbody2D>();
            float timer = 0f;

            if(hitObject.GetComponent<FlyMovement>() != null)
            {
                hitObject.GetComponent<FlyMovement>().GetGrabbed();
            }

            while(Vector2.Distance(frog.position, target) > arriveDistance && timer < maxPullTime)
            {
                timer += Time.deltaTime;

                Vector2 dir = (target - (Vector2)frog.position).normalized;
                rb.AddForce(dir * pullForce * (power/3));

                tongue.SetPosition(0, frog.position);
                tongue.SetPosition(1, target);

                yield return new WaitForFixedUpdate();
            }

            // little boost when eaten fly
            Vector2 boostdir = (target - (Vector2)frog.position).normalized;
            rb.AddForce(boostdir * boostForce * (power/3), ForceMode2D.Impulse);
            isPulling = false;
        } 
        power = 0;

        
        t = 0;
        while(t < 1f)
        {
            t += Time.deltaTime * tongueSpeed * 2f;
            Vector2 start = frog.position;
            tongue.SetPosition(0, start);
            tongue.SetPosition(1, Vector2.Lerp(target, start, t));
            yield return null;
        }

        tongue.enabled = false;
        isShooting = false;
    }

}
