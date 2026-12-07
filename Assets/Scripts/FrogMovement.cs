using Unity.Mathematics;
using UnityEngine;

public class FrogMovement : Movement
{

    private float horizontal;
    [SerializeField] float horizontalForce = 5;
    [SerializeField] float verticalForce = 5;
    private float jumpPowerTimer = 0;
    private int facing = 1;


    public override void Update()
    {
        base.Update();

    }

    void FixedUpdate()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if(MoveValid()) SmallJump();

        if (isGrounded)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.None;
        }


        if (!isGrounded && MouseAim.aim.isPulling) AirControl();
        

        //if(horizontal > 0) facing = 1;
        //if(horizontal < 0) facing = -1;
        transform.localScale = new Vector3(facing, 1, 1);

    }

    void SmallJump()
    {
        rb.AddForce(Vector2.right * horizontal * horizontalForce, ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * verticalForce, ForceMode2D.Impulse);
    }

    void AirControl()
    {
        rb.AddForce(Vector2.right * horizontal * airForce, ForceMode2D.Impulse);
    }

    bool MoveValid()
    {
        if(Mathf.Abs(horizontal) > 0 && isGrounded && Mathf.Abs(rb.linearVelocity.x) < 3) return true;

        return false;
    }
}
