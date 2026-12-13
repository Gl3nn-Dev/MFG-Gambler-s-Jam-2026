using System.Collections;
using UnityEditor;
using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed;
    public float airForce;
    public float speedMulti;

    public float jumpPower;

    public bool stunned;
    public bool isGrounded;

    public AudioClip KoSound;

    [SerializeField] Transform groundCheck;
    [SerializeField] float groundRadius = 0.15f;
    [SerializeField]  protected LayerMask groundLayer;

    protected Rigidbody2D rb;
    protected Collider2D coll;
    protected Animator anim;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        anim.enabled = false;
    }

    
    public virtual void Update()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
    }

    public void SetSpeed(float s)
    {
        speed = s;
    }

    public void SetJumpPower(float j)
    {
        jumpPower = j;
    }

    public void Stun(float sec)
    {
        StartCoroutine(StunCoroutine(sec));
    }

    IEnumerator StunCoroutine(float sec)
    {
        stunned = true;
        anim.enabled = true;
        if(anim != null) anim.Play("Knocked Out"); 
        SoundFXManager.instance.PlaySoundClip(KoSound, transform, 1, 1, 1);
        yield return new WaitForSeconds(sec);
        if(anim != null) anim.Rebind();
        anim.enabled = false;
        stunned = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}
