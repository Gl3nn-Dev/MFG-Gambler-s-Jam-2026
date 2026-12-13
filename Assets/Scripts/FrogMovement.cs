using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class FrogMovement : Movement
{
    private float hopTimer;
    public float hopCooldown = 0.65f;

    private float jumpBuffer;
    public float jumpBufferTime = 0.15f;

    public float onGroundRadius = 2;
    public float uprightSpeed = 5f;
    private bool onGround;

    public ParticleSystem particle;

    private float horizontal;
    [SerializeField] float horizontalForce = 5;
    [SerializeField] float verticalForce = 5;
    private float jumpPowerTimer = 0;
    private int facing = 1;

    public float KOCheckX = 1f;
    public float KOCheckY = 1f;
    public float KOTime;

    public LayerMask ingoreKOMask;

    Vector2 lastVel;

    public AudioClip smallFall;


    public override void Update()
    {
        base.Update();

        horizontal = Input.GetAxisRaw("Horizontal");
        if (!isGrounded && MouseAim.aim.isPulling && !stunned) AirControlPull();
        //if (!isGrounded && !MouseAim.aim.isPulling && !stunned) AirControl();

        if (isGrounded && Input.GetKey(KeyCode.Space) && !stunned) jumpBuffer = jumpBufferTime;
        jumpBuffer -= Time.deltaTime;

        if(MouseAim.aim.power < 11)
        {
            var main = particle.main;
            main.startColor = Color.green;
            var emission = particle.emission;
            emission.rateOverTime = 10 * MouseAim.aim.power;
        }else if(MouseAim.aim.power == 11)
        {
            var main = particle.main;
            main.startColor = Color.red;
            var emission = particle.emission;
            emission.rateOverTime = 50 * MouseAim.aim.power;
        }
        

    }

    void FixedUpdate()
    {
        hopTimer -= Time.fixedDeltaTime;

        if(!MouseAim.aim.isPulling && !stunned) RotateBack();

        if(jumpBuffer > 0 && isGrounded && !stunned)
        {
            Jump();
            jumpBuffer = 0;
            hopTimer = hopCooldown;
        }
        else if(MoveValid() && hopTimer <= 0 && !stunned)
        {
            SmallJump(); 
            hopTimer = hopCooldown;
        }




        transform.localScale = new Vector3(facing, 1, 1);

        lastVel = rb.linearVelocity;

        if(Mathf.Abs(rb.angularVelocity) < 300 && isGrounded && !stunned)
        {
            float spin = Mathf.Abs(rb.angularVelocity); // read BEFORE zeroing
            rb.angularVelocity = 0;

            if(spin < 20 && Mathf.Abs(Mathf.DeltaAngle(rb.rotation, 0)) < 10)
                rb.rotation = 0;
            else
                rb.MoveRotation(Mathf.LerpAngle(rb.rotation, 0, uprightSpeed * Time.fixedDeltaTime));
        }

    }

    void SmallJump()
    {
        rb.AddForce(Vector2.right * horizontal * horizontalForce, ForceMode2D.Impulse);
        rb.AddForce(Vector2.up * verticalForce, ForceMode2D.Impulse);
    }

    void AirControlPull()
    {
        rb.AddForce(Vector2.right * horizontal * airForce * 0.3f * Time.deltaTime, ForceMode2D.Impulse);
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if((ingoreKOMask.value & (1 << collision.gameObject.layer)) != 0) return;

        if(Mathf.Abs(lastVel.x) > KOCheckX || Mathf.Abs(lastVel.y) > KOCheckY)
            {
                Stun(KOTime);
                if(!MouseAim.aim.isPulling) MouseAim.aim.power = 0;
        }
        else if(Mathf.Abs(lastVel.x) > 12f || Mathf.Abs(lastVel.y) > 12f)
        {
            SoundFXManager.instance.PlaySoundClip(smallFall, transform, 0.3f, 1.4f, 1.6f);
        }

        
    }
}
