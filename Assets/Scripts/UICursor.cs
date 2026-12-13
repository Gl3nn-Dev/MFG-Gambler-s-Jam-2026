using UnityEngine;
using UnityEngine.EventSystems;

public class UICursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Transform buttonTransform;   // sleep hier je button in
    [SerializeField] private float hoverScale = 1.1f;     // hoeveel groter bij hover
    [SerializeField] private float speed = 10f;           // hoe snel de lerp gaat

    private Vector3 normalScale;
    private Vector3 targetScale;

    void Start()
    {
        if (buttonTransform == null) buttonTransform = transform;
        normalScale = buttonTransform.localScale;
        targetScale = normalScale;
    }

    void Update()
    {
        buttonTransform.localScale = Vector3.Lerp(
            buttonTransform.localScale,
            targetScale,
            speed * Time.unscaledDeltaTime
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = normalScale;
    }
}