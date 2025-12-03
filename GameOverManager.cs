using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;
    
    void Awake()
    {
        // Singleton para manter entre cenas
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    public void CarregarGameOver()
    {
        // Salva o nome da fase atual
        string faseAtual = SceneManager.GetActiveScene().name;
        PlayerPrefs.SetString("FaseAnterior", faseAtual);
        PlayerPrefs.Save();
        
        // Carrega a cena de gameover
        SceneManager.LoadScene("GameOver");
    }
    
    public void ReiniciarFase()
    {
        // Pega a fase salva
        string faseAnterior = PlayerPrefs.GetString("FaseAnterior", "fase0");
        
        // Volta para a fase que estava jogando
        SceneManager.LoadScene(faseAnterior);
    }
}

