using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator animator;
    private ContolsLogic player;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        player = GetComponent<ContolsLogic>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        // Atualiza o parâmetro IsRunning baseado no movimento
        if (animator != null && player != null)
        {
            animator.SetBool("isRunning", player.IsWalking());
        }
        
        // Vira o sprite baseado na direção do movimento
        if (player != null)
        {
            float horizontal = player.GetHorizontalInput();
            
            if (horizontal < 0) // Movendo para esquerda
            {
                // Vira o sprite para esquerda (inverte o scale X)
                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = true;
                }
                else
                {
                    // Se não tiver SpriteRenderer, usa transform
                    transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
            }
            else if (horizontal > 0) // Movendo para direita
            {
                // Vira o sprite para direita (normal)
                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = false;
                }
                else
                {
                    // Se não tiver SpriteRenderer, usa transform
                    transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
                }
            }
        }
    }
}

