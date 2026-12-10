using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public static CameraScript GameCamera;

    [Header("Follow")]
    [SerializeField] private float smoothTime = 0.2f;
    public Vector2 followOffset;

    [Header("Shake")]
    [SerializeField] private float shakeMultiplier = 0.15f;
    [SerializeField] private float maxMagnitude = 0.8f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeFrequency = 25f;

    private Rigidbody2D target;

    private Vector2 velocity;
    private Vector2 basePos;
    

    private float currentShakeDuration;
    private float currentShakeMagnitude;
    private float seedX, seedY;

    void Awake()
    {
        if(GameCamera == null)
        {
            GameCamera = this;
        }
    }

    void Start()
    {
        SearchTarget();

        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);

        if(target != null) transform.position = new Vector3(
            target.position.x + followOffset.x,
            target.position.y + followOffset.y,
            transform.position.z
        );

        basePos = transform.position;
    }

    void LateUpdate()
    {
        if(target == null) SearchTarget();
        if(target == null) return;

        Vector2 targetPos = target.position + followOffset;
        basePos = Vector2.SmoothDamp(basePos, targetPos, ref velocity, smoothTime);

        Vector2 shake = Vector2.zero;
        if(currentShakeDuration > 0f)
        {
            float t = Time.time * shakeFrequency;
            shake.x = (Mathf.PerlinNoise(seedX, t) - 0.5f) * currentShakeMagnitude * currentShakeDuration;
            shake.y = (Mathf.PerlinNoise(seedY, t) - 0.5f) * currentShakeMagnitude * currentShakeDuration;
            currentShakeDuration -= Time.deltaTime;
        }

        transform.position = new Vector3(basePos.x + shake.x, basePos.y + shake.y, transform.position.z);
    }

    void SearchTarget()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if(player != null) target = player.GetComponent<Rigidbody2D>();
    }

    public void CameraShake(float damage, float duration = 0)
    {
        currentShakeMagnitude = Mathf.Min(damage * shakeMultiplier, maxMagnitude);
        currentShakeDuration = duration <= 0 ? shakeDuration : duration;
    }
}