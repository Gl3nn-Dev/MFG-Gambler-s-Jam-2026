using UnityEngine;

public class EyeAnimation : MonoBehaviour
{  
    [Header("Eye Settings")]
    public Transform eyes;
    public float moveradius;
    public float eyeSpeed;
    public LayerMask eyeInterest;
    public float detectRange;

    private Vector3 startEyePos;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startEyePos = eyes.localPosition;
    }

    void Update()
    {
        Eyes();
    }

    void Eyes()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectRange, eyeInterest);

        Vector2 targetOffset = Vector2.zero;
        Collider2D closest = null;
        float closestDistance = Mathf.Infinity;

        foreach(var hit in hits)
        {
            if(hit.gameObject == gameObject) continue;

            float distance = Vector2.Distance(transform.position, hit.transform.position);
            if(distance < closestDistance)
            {
                closestDistance = distance;
                closest = hit;
            }
        }

        if(closest != null)
        {
            Vector2 direction = ((Vector2)closest.transform.position - (Vector2)transform.position).normalized;
            targetOffset = direction * moveradius;
        }
        else
        {
            Vector2 direction = rb.linearVelocity.normalized;
            targetOffset = direction * moveradius;
        }

        eyes.localPosition = Vector2.Lerp(eyes.localPosition, startEyePos + (Vector3)targetOffset, Time.deltaTime * eyeSpeed);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
}