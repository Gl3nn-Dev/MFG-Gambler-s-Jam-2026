using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;

    public float highestReach;
    public float xCordToMeter = 1;
    public Transform highestBar;
    public TextMeshProUGUI highestText;

    private GameObject player;
    private float startYCord;
    private float highestWorldY;

    void Awake()
    {
        if(gameManager == null) gameManager = this;
        
        player = GameObject.FindWithTag("Player");
    }

    void Start()
    {
        startYCord = player.transform.position.y;
        highestWorldY = startYCord;
        highestReach = 0;
    }

    void Update()
    {
        SetReach();
        highestText.text = Mathf.RoundToInt(highestReach * xCordToMeter) + "m";
        highestBar.position = new Vector2(player.transform.position.x, highestWorldY);
    }

    void SetReach()
    {
        float y = player.transform.position.y;
        if (y > highestWorldY) highestWorldY = y;

        highestReach = highestWorldY - startYCord;
        UIManager.UImanager.SetHight(Mathf.Max(0, (y - startYCord) * xCordToMeter));
    }


}
