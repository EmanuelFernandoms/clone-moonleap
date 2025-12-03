using UnityEngine;

public class EntityStats : MonoBehaviour
{
    public float velocidadeBase;
    public float velocidade;
    public int hp;
    public int max_hp;
    

    void Start()
    {
        hp = max_hp;
    }

    void Update()
    {
        Death();
    }

    public void Death()
    {
        if (hp <= 0)
        {
            // Se for o player, carrega gameover antes de destruir
            if (gameObject.CompareTag("Player"))
            {
                GameOverManager gameOverManager = FindObjectOfType<GameOverManager>();
                if (gameOverManager == null)
                {
                    // Cria o GameOverManager se não existir
                    GameObject goManager = new GameObject("GameOverManager");
                    gameOverManager = goManager.AddComponent<GameOverManager>();
                }
                gameOverManager.CarregarGameOver();
            }
            else
            {
                // Se não for player, apenas destroi
                Destroy(this.gameObject);
            }
        }
    }

}
