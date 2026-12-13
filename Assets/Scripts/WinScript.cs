using UnityEngine;
using System.Collections;

public class WinScript : MonoBehaviour
{
    public GameObject winScreen;
    public float radius = 2f;
    public float slowDuration = 1f;

    private Transform player;
    private bool won = false;

    void Start()
    {
        winScreen.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (won || player == null) return;

        if (Vector2.Distance(transform.position, player.position) <= radius)
        {
            won = true;
            StartCoroutine(SlowStop());
        }
    }

    IEnumerator SlowStop()
    {
        float t = 0f;
        while (t < slowDuration)
        {
            t += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(1f, 0f, t / slowDuration);
            yield return null;
        }

        Time.timeScale = 0f;
        winScreen.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}