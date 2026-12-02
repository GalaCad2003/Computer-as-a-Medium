using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public PlayerHealth playerHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerHealth = player.GetComponent<PlayerHealth>();
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Ensure it only triggers when colliding with the Player
        if (other.CompareTag("Player"))
        {
            if (playerHealth != null)
            {
                if (playerHealth.health >= 100)
                {
                    Destroy(gameObject);
                }
                else
                {
                    playerHealth.health += 10;
                    Destroy(gameObject);
                }
            }
        }
    }
}
