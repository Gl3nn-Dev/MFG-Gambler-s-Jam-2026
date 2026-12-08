using Unity.Mathematics;
using UnityEngine;

public class FrogMovement : Movement
{
    private float hopTimer;
    public float hopCooldown = 0.65f;

    private float jumpBuffer;
    public float jumpBufferTime = 0.15f;

    public float onGroundRadius = 2;
    public float uprightSpeed = 5f;
    private bool onGround;

    private float horizontal;
    [SerializeField] float horizontalForce = 5;
    [SerializeField] float verticalForce = 5;
    private float jumpPowerTimer = 0;
    private int facing = 1;


    public override void Update()
    {
        base.Update();

        RotateBack();

        horizontal = Input.GetAxisRaw("Horizontal");
        if (!isGrounded && MouseAim.aim.isPulling) AirControl();

        if (isGrounded && Input.GetKey(KeyCode.Space)) jumpBuffer = jumpBufferTime;
        jumpBuffer -= Time.deltaTime;
    }

    void FixedUpdate()
    {
        hopTimer -= Time.fixedDeltaTime;


        if(jumpBuffer > 0 && isGrounded)
        {
            Jump();
            jumpBuffer = 0;
            hopTimer = hopCooldown;
        }
        else if(MoveValid() && hopTimer <= 0)
        {
            SmallJump(); 
            hopTimer = hopCooldown;
        }



        rb.constraints = isGrounded ? RigidbodyConstraints2D.FreezeRotation : RigidbodyConstraints2D.None;
        transform.localScale = new Vector3(facing, 1, 1);

    }

    void SmallJump()
    {
        rb.AddForce(Vector2.right * horizontal * horizontalForce, ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * verticalForce, ForceMode2D.Impulse);
    }

    void AirControl()
    {
        rb.AddForce(Vector2.right * horizontal * airForce * Time.deltaTime, ForceMode2D.Impulse);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); // so landing speed doesn't cancel it
        rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        rb.AddForce(Vector2.right * (horizontalForce * 1.5f) * horizontal, ForceMode2D.Impulse);
    }

    bool MoveValid()
    {
        if(Mathf.Abs(horizontal) > 0 && isGrounded && Mathf.Abs(rb.linearVelocity.x) < 3) return true;

        return false;
    }

    void RotateBack()
    {
        onGround = Physics2D.OverlapCircle(transform.position, onGroundRadius, groundLayer);
        if (onGround && (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)))
        {
            rb.angularVelocity = 0;
            rb.rotation = Mathf.LerpAngle(rb.rotation, 0, uprightSpeed * Time.fixedDeltaTime);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, onGroundRadius);
    }
}
