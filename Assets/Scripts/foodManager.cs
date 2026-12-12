using System;
using UnityEngine;

public class foodManager : MonoBehaviour
{
    public static foodManager food;

    public float currentFood;
    public float maxFood = 200;
    public float decayMulti = 3;
    public float foodPerFly = 50;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        food = this;   
        currentFood = maxFood;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        currentFood -= Time.fixedDeltaTime * decayMulti;

        if(currentFood < 0)
        {
            Debug.Log("you died");
        }
    }

    public void addFood()
    {
        currentFood = MathF.Min(currentFood + foodPerFly, maxFood);
    }
}
