using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager UImanager;

    public TextMeshProUGUI hightText;

    void Awake()
    {
        if(UImanager == null) UImanager = this;
    }

    public void SetHight(float reach)
    {
        hightText.text = Mathf.RoundToInt(reach).ToString() + " Meter";
    }


}
