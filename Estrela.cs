using UnityEngine;

public class Estrela : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Se o player encostar, coleta a estrela
        if (other.CompareTag("Player"))
        {
            // Notifica o gerenciador de fase
            FaseManager faseManager = FindObjectOfType<FaseManager>();
            if (faseManager != null)
            {
                faseManager.ColetarEstrela();
            }
            
            // Desativa a estrela (coletada)
            gameObject.SetActive(false);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Se o player encostar, coleta a estrela
        if (collision.gameObject.CompareTag("Player"))
        {
            // Notifica o gerenciador de fase
            FaseManager faseManager = FindObjectOfType<FaseManager>();
            if (faseManager != null)
            {
                faseManager.ColetarEstrela();
            }
            
            // Desativa a estrela (coletada)
            gameObject.SetActive(false);
        }
    }
}

