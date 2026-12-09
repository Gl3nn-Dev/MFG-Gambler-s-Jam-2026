using UnityEngine;

public class Cloud : MonoBehaviour
{
    public float speed = 5;
    public float lifeTime = 30;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }
}
