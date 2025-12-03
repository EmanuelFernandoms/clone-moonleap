using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private EntityStats entity;
    private Rigidbody2D rb2d;
    private int direction = -1; // -1 = esquerda, 1 = direita
    
    void Start()
    {
        entity = GetComponent<EntityStats>();
        rb2d = GetComponent<Rigidbody2D>();
    }
    
    void FixedUpdate()
    {
        // Move
        rb2d.linearVelocity = new Vector2(direction * entity.velocidade, rb2d.linearVelocity.y);
        
        // Verifica se tem chão na frente
        Vector2 checkPos = new Vector2(transform.position.x + (direction * 0.5f), transform.position.y - 0.5f);
        RaycastHit2D hit = Physics2D.Raycast(checkPos, Vector2.down, 0.5f);
        
        // Se não há chão, vira
        if (hit.collider == null)
        {
            direction *= -1;
            // Preserva o tamanho do sprite ao virar
            Vector3 scale = transform.localScale;
            transform.localScale = new Vector3(Mathf.Abs(scale.x) * direction, scale.y, scale.z);
        }
    }
    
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

