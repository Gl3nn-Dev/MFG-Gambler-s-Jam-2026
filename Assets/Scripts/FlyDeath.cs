using UnityEngine;

public class FlyDeath : MonoBehaviour
{
    public LayerMask allMask;
    public float deathRadius;
    public Vector2 startpos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startpos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, deathRadius, allMask);
        
        if(hit != null && hit.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            GameObject copy = Instantiate(gameObject, startpos, Quaternion.identity);
            copy.SetActive(false);
            FlySpawner.spawner.spawnFly(startpos, copy, startpos);
            Destroy(gameObject);
            foodManager.food.addFood();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, deathRadius);
    }




}
