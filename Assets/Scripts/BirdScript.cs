using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public float baseSpeed;
    public float randomSpeed;
    public LayerMask playerLayer;
    public float lifeTime = 15;

    private Rigidbody2D rb;
    private float speed;
    private bool hit = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        speed += baseSpeed + Random.Range(-randomSpeed, randomSpeed);
        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        if(hit) return;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    void Update()
    {
        if (hit)
        {
            rb.gravityScale = 2;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if((playerLayer.value & (1 << collision.gameObject.layer)) == 0) return;

        hit = true;
    }
}
