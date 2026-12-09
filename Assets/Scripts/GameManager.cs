using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;

    public float highestReach;
    public float xCordToMeter = 1;

    private GameObject player;
    private float startYCord;

    void Awake()
    {
        if(gameManager == null) gameManager = this;
        
        player = GameObject.FindWithTag("Player");
    }

    void Start()
    {
        highestReach = 0;
        startYCord = player.transform.position.y;
    }

    void Update()
    {
        SetReach();
    }

    void SetReach()
    {
        float yCordPlayer = player.transform.position.y - startYCord;

        if(yCordPlayer > highestReach) highestReach = yCordPlayer;
        UIManager.UImanager.SetHight(yCordPlayer * xCordToMeter);
    }


}
