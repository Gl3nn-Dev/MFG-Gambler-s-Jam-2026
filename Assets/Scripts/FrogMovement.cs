using Unity.Mathematics;
using UnityEngine;

public class FrogMovement : Movement
{
    public float hopCooldown = 0.2f;
    public float hopStrenght;
    public Rigidbody2D rb;

    private float horizontal;

    void FixedUpdate()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        if(isGrounded) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        if(Mathf.Abs(horizontal) > 0 & isGrounded) Move();
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, hopStrenght);
    }
}
