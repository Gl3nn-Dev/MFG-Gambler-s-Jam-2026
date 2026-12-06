using UnityEngine;

public class CosAnimation : MonoBehaviour
{
    public Transform body;
    
    [Header("Vertical Squise Settings")]
    public float squiseSpeed;
    public float squiseAmplitude;

    [Header("Horizontal Squise Settings")]
    public float stretchSpeed;
    public float stretchAmplitude;

    [Header("Rotation Settings")]
    public float rotateSpeed;
    public float rotation;

    [Header("Hover Settings")]
    public float hoverSpeed;
    public float hoverAmplitude;

    protected float offSet;

    protected Vector3 startBody;
    protected Vector3 startRotation;

    protected virtual void Start()
    {
        startBody = body.localScale;
        startRotation = transform.eulerAngles;
        offSet = Random.Range(0, 10);
    }

    protected virtual void Update()
    {
        float t = Time.time * squiseSpeed;
        float s = Time.time * stretchSpeed;
        float r = Time.time * rotateSpeed;

        body.localRotation = Quaternion.Euler(0, 0, startRotation.z + Mathf.Cos(r + offSet) * rotation);
        body.localScale = startBody + new Vector3(Mathf.Cos(s + offSet) * stretchAmplitude, Mathf.Cos(t + offSet) * squiseAmplitude, 0);
    }
}
