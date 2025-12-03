using UnityEngine;

public class EspinhoInvertido : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Se o player encostar, ele morre
        if (other.CompareTag("Player"))
        {
            EntityStats playerStats = other.GetComponent<EntityStats>();
            if (playerStats != null)
            {
                playerStats.hp = 0; // Mata instantaneamente
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Se o player encostar, ele morre
        if (collision.gameObject.CompareTag("Player"))
        {
            EntityStats playerStats = collision.gameObject.GetComponent<EntityStats>();
            if (playerStats != null)
            {
                playerStats.hp = 0; // Mata instantaneamente
            }
        }
    }
}

