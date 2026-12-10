using UnityEngine;

public class GravityMaker : MonoBehaviour
{
    public float fieldRadius;
    public LayerMask playerMask;
    public float fieldPull;
    public bool rotateTowards = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, fieldRadius, playerMask);

        if(hit != null)
        {
            Rigidbody2D rb = hit.gameObject.GetComponent<Rigidbody2D>();

            Vector2 direction = (transform.position - hit.transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            float falloff = 1f - Mathf.Clamp01(Vector2.Distance(transform.position, hit.transform.position) / fieldRadius); // 1 up close, 0 at the edge of the field

            rb.AddForce(Vector2.up * direction * fieldPull * falloff, ForceMode2D.Force);
            rb.AddForce(Vector2.right * direction * fieldPull * falloff, ForceMode2D.Force);

            if(rotateTowards) rb.MoveRotation(Mathf.LerpAngle(rb.rotation, angle + 90, 10 * Time.fixedDeltaTime));
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, fieldRadius);
    }
}
