using Unity.Mathematics;
using UnityEngine;

public class FrogMovement : Movement
{
    public float hopCooldown = 0.2f;
    public float hopStrenght;

    private float horizontal;
    private float hopTimer = 0;
    private float jumpPowerTimer = 0;

    public override void Update()
    {
        base.Update();

        hopTimer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        horizontal = Input.GetAxis("Horizontal");
        if(isGrounded && rb.linearVelocity.y <= 0) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if(!isGrounded) rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        if(MoveValid()) Move();
    }

    void Move()
    {
        hopTimer = hopCooldown;
        rb.linearVelocity = new Vector2(horizontal * speed, hopStrenght);
    }

    bool MoveValid()
    {
        if(Mathf.Abs(horizontal) > 0 && isGrounded && hopTimer <= 0) return true;

        return false;
    }
}
