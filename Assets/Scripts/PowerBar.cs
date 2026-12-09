using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerBar : MonoBehaviour
{
    public Image bar;
    public TextMeshProUGUI text;
    public Image image;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        float p = MouseAim.aim.power;

        bar.fillAmount = p >= 11f ? 1f : p % 1f;

        text.text = Mathf.FloorToInt(MouseAim.aim.power).ToString("F0");

        float t = MouseAim.aim.power / 11f;
        float k = 1f - t * t;
        image.color = new Color(1f, k, k, 1f);
    }
}
