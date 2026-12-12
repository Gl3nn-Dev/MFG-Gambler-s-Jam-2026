using UnityEngine;

public class Respawn : MonoBehaviour
{
    public Transform respawnPoint;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        other.transform.position = respawnPoint.position;
        other.attachedRigidbody.linearVelocity = Vector2.zero;
        MouseAim.aim.stopTongue();
    }
}