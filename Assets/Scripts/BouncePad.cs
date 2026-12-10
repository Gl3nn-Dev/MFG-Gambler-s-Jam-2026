using UnityEngine;

public class BouncePad : MonoBehaviour
{
    public float radius;
    public LayerMask playerMask;
    public float force = 100;
    float cooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cooldown = 0.2f;
    }

    // Update is called once per frame
    void Update()
    {
        cooldown -= Time.deltaTime;

        Collider2D hit = Physics2D.OverlapCircle(transform.position, radius, playerMask);

        if(hit != null && cooldown <= 0f)
        {
            hit.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * force, ForceMode2D.Impulse);
            cooldown = 0.2f;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
