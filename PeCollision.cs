using UnityEngine;

public class PeCollision : MonoBehaviour
{
    public ContolsLogic player;
    
    void FixedUpdate()
    {
        // Verifica se o BoxCollider está tocando algo
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null && player != null)
        {
            // Verifica se está tocando qualquer camada (todas as camadas)
            bool isGrounded = collider.IsTouchingLayers(-1);
            player.SetGrounded(isGrounded);
        }
    }
}

