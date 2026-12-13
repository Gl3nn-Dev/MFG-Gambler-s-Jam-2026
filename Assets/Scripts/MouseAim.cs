using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

public class MouseAim : MonoBehaviour
{
    public static MouseAim aim;

    public Transform frog;
    public Transform aimGlow;
    public Transform customMouse;
    public Transform tongueTip;
    public LineRenderer tongue;

    public float radius;
    public LayerMask allLayers;
    public float power;
    public float tongueSpeed = 6f;

    Vector2 shootpoint;
    bool hasTarget;
    bool isShooting = false;
    Vector2 frogPosition;

    GameObject hitObject;

    public AudioSource Stretchsrc;
    float lastTongueLen;
    float smoothGrowth;
    public AudioClip lickClip;

    public float pullForce = 40f;
    public float arriveDistance = 0.5f;
    public float arriveSpeedScale = 0.1f;  // extra distance per unit of speed
    public float maxArriveDistance = 3f;


    public float currentarriveDistance = 0.5f;
    public float boostForce = 8f;
    public ParticleSystem boostEffect;
    public float maxPullTime = 2f;
    private float timer;
    private float multiCounter;
    public float elevenMulti;

    public bool isPulling;
    public bool glowOnEnemy;

    public float pullGravity;
    public float normalGravity = 2.5f;
    
    public float lockOnDistance = 0.75f;
    public float currentLockOnDis;
    public float lockOnScale = 0.1f;  // extra distance per unit of speed
    public float maxlockOnDis = 3f;

    Coroutine tongueCo;

    SpriteRenderer glowSr;

    void Awake()
    {
        if(aim == null) aim = this;
    }

    void Start()
    {
        multiCounter = 1;
        Cursor.visible = false;
        glowSr = aimGlow.GetComponent<SpriteRenderer>();
        tongueTip.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        currentarriveDistance = arriveDistance;
    }


    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        customMouse.position = mousePosition;

        frogPosition = frog.position;

        if(isPulling) frog.GetComponent<Rigidbody2D>().gravityScale = pullGravity;
        else frog.GetComponent<Rigidbody2D>().gravityScale = normalGravity;


        if (isShooting)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && isShooting)
            {
                stopTongue();
            }
          return;  
        }

        glowSr.enabled = glowOnEnemy;
        
        

        timer -= Time.deltaTime;

        currentLockOnDis = Mathf.Min(lockOnDistance + frog.gameObject.GetComponent<Rigidbody2D>().linearVelocity.magnitude * lockOnScale, maxlockOnDis);
        
        if(power == 11)
        {
            multiCounter = elevenMulti;
        }
        else
        {
            multiCounter = 1;
        }


        Vector2 offset = Vector2.ClampMagnitude(mousePosition - frogPosition, radius);
        Vector2 aimPos = frogPosition + offset;

        hasTarget = false;
        float closestDistance = Mathf.Infinity;

        
        Collider2D[] hit = Physics2D.OverlapCircleAll(aimPos, currentLockOnDis, allLayers);

        for(int i = 0; i < hit.Length; i++)
        {
            if (!hit[i].CompareTag("Grabbable")) continue;
            
            float distance = Vector2.Distance(aimPos, hit[i].transform.position);

            if(distance < closestDistance)
            {
                closestDistance = distance;
                shootpoint = hit[i].transform.position;
                hitObject = hit[i].gameObject;
                hasTarget = true;
            }
        }

        glowOnEnemy = hasTarget;
        aimGlow.position = hasTarget ? shootpoint : aimPos;

        if (Input.GetKey(KeyCode.Mouse0) && !frog.gameObject.GetComponent<FrogMovement>().stunned)
        {
            if(power > 0)
            {
                float slow = Mathf.Lerp(1f, 0.1f, Mathf.InverseLerp(7f, 11f, power));
                power += Time.deltaTime * 10f / (0.3f + power/3) * slow; 
            } 
            else power += Time.deltaTime * 7;
            if(power > 11) power = 11;
            
        }


        if (Input.GetKeyUp(KeyCode.Mouse0)  && timer <= 0 && !frog.gameObject.GetComponent<FrogMovement>().stunned)
        {
            timer = 0.1f;
            Vector2 target = hasTarget ? shootpoint : (Vector2)aimGlow.position;
            tongueCo = StartCoroutine(tongueRoutine(target, hasTarget));
            
        }
        
    }

    IEnumerator tongueRoutine(Vector2 target, bool hit)
    {
        bool hadTarget = hit && hitObject != null;
        Transform targetTf = hadTarget ? hitObject.transform : null;

        isShooting = true;

        tongue.enabled = true;
        tongueTip.gameObject.GetComponent<SpriteRenderer>().enabled = true;
        glowSr.enabled = false;

        lastTongueLen = 0f;

        // extend
        float t = 0;
        while(t < 1f)
        {
            if (hadTarget)
            {
                if (targetTf != null) target = targetTf.position;
                else { stopTongue(); yield break; }
            }
            t += Time.deltaTime * tongueSpeed;
            Vector2 start = frogPosition;
            tongue.SetPosition(0, start);
            tongue.SetPosition(1, Vector2.Lerp(start, target, t));
            tongueTip.position = Vector2.Lerp(start, target, t);
            yield return null;
        }

    
        SoundFXManager.instance.PlaySoundClip(lickClip, frog, 0.3f, 0.8f, 1.5f);

        if (hit)
        {
            isPulling = true;
            Rigidbody2D rb = frog.GetComponent<Rigidbody2D>();
            float countdown = 0f;

            lastTongueLen = Vector2.Distance(frog.position, target);
            smoothGrowth = 0f;


            while(countdown < maxPullTime)
            {
                currentarriveDistance = Mathf.Min(arriveDistance + rb.linearVelocity.magnitude * arriveSpeedScale, maxArriveDistance);

                if(Vector2.Distance(frogPosition, target) <= currentarriveDistance) break;

            if (hadTarget)
            {
                if (targetTf != null) target = targetTf.position;
                else { stopTongue(); yield break; }
            }
                countdown += Time.deltaTime;

                Vector2 dir = (target - (Vector2)frogPosition).normalized;
                rb.AddForce(dir * pullForce * (power/3) * multiCounter);

                tongue.SetPosition(0, frogPosition);
                tongue.SetPosition(1, target);
                tongueTip.position = target;
                UpdateStretchSound();

                yield return new WaitForFixedUpdate();
            }

            StopStretchSound();
            glowOnEnemy = false;

            // little boost when eaten fly
            Vector2 boostdir = (target - (Vector2)frogPosition).normalized;
            rb.AddForce(boostdir * boostForce * (power/3) * multiCounter, ForceMode2D.Impulse);
            boostEffect.Play();
            isPulling = false;
        } 
        power = 0;

        
        t = 0;
        while(t < 1f)
        {
            if (hadTarget)
            {
                if (targetTf != null) target = targetTf.position;
                else { stopTongue(); yield break; }
            }
            t += Time.deltaTime * tongueSpeed * 2f;
            Vector2 start = frogPosition;
            tongue.SetPosition(0, start);
            tongue.SetPosition(1, Vector2.Lerp(target, start, t));
            tongueTip.position = Vector2.Lerp(target, start, t);
            yield return null;
        }

        tongueTip.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        tongue.enabled = false;
        isShooting = false;
        StopStretchSound();
    }

    public void stopTongue()
    {
        if(tongueCo != null) StopCoroutine(tongueCo);
        tongueCo = null;
        isShooting = false;
        isPulling = false;
        tongue.enabled = false;
        tongueTip.gameObject.GetComponent<SpriteRenderer>().enabled = false;
        glowSr.enabled = false;
        power = 0;
        timer = 0.1f;
        StopStretchSound();
    }

    void OnDrawGizmos()
    {
        if (aimGlow != null) Gizmos.DrawWireSphere(aimGlow.position, currentLockOnDis);
    }

    void UpdateStretchSound()
    {
        float dt = Mathf.Max(Time.deltaTime, 0.0001f);
        float len = Vector2.Distance(frog.position, tongueTip.position);
        float growth = (len - lastTongueLen) / dt;
        lastTongueLen = len;

        smoothGrowth = Mathf.Lerp(smoothGrowth, growth, 0.1f); // smooths out the jitter

        float speed01 = Mathf.InverseLerp(1f, 15f, smoothGrowth); // below 1 = silent, 15 = max

        Stretchsrc.volume = Mathf.Lerp(Stretchsrc.volume, speed01, 0.2f);
        Stretchsrc.pitch = Mathf.Lerp(Stretchsrc.pitch, Mathf.Lerp(1f, 1.6f, speed01), 0.1f);
    }

    void StopStretchSound()
    {
        Stretchsrc.volume = 0f;
    }

}
