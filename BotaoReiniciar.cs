using UnityEngine;

public class BotaoReiniciar : MonoBehaviour
{
    public void Reiniciar()
    {
        // Chama o método de reiniciar do GameOverManager
        GameOverManager gameOverManager = FindObjectOfType<GameOverManager>();
        if (gameOverManager != null)
        {
            gameOverManager.ReiniciarFase();
        }
        else
        {
            // Se não encontrar, cria um novo
            GameObject goManager = new GameObject("GameOverManager");
            GameOverManager manager = goManager.AddComponent<GameOverManager>();
            manager.ReiniciarFase();
        }
    }
}

