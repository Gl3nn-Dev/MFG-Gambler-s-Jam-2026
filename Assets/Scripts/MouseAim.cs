using UnityEngine;

public class MouseAim : MonoBehaviour
{
    public Transform frog;
    public Transform aimPoint;
    public float radius;

    void Update()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 frogPosition = frog.position;

        Vector2 offset = mousePosition - frogPosition;
        offset = Vector2.ClampMagnitude(offset, radius);

        aimPoint.position = frogPosition + offset;
    }
}
