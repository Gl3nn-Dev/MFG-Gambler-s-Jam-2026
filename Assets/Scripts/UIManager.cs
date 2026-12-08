using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager UImanager;

    public TextMeshProUGUI highestReachText;

    void Awake()
    {
        if(UImanager == null) UImanager = this;
    }

    public void SetHighestReach(float reach)
    {
        highestReachText.text = Mathf.RoundToInt(reach).ToString() + " Meter";
    }


}
