using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager UImanager;

    public TextMeshProUGUI hightText;

    public Image hungerBar;

    void Awake()
    {
        if(UImanager == null) UImanager = this;
    }

    void Update()
    {
        hungerBar.fillAmount = foodManager.food.currentFood / foodManager.food.maxFood;
    }

    public void SetHight(float reach)
    {
        hightText.text = Mathf.RoundToInt(reach).ToString() + " Meter";
    }


}
