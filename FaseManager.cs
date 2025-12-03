using UnityEngine;
using UnityEngine.SceneManagement;
using System.Text.RegularExpressions;

public class FaseManager : MonoBehaviour
{
    private int estrelasColetadas = 0;
    private int totalEstrelas = 0;
    
    private static GameObject persistentMusic;
    void Awake()
    {
        // Procura por um GameObject chamado "musica" na cena
        GameObject localMusic = GameObject.Find("musica");

        if (persistentMusic == null)
        {
            if (localMusic != null)
            {
                DontDestroyOnLoad(localMusic);
                persistentMusic = localMusic;
            }
        }
        else
        {
            // Se já existe música persistente, destrói a cópia local desta cena (se for diferente)
            if (localMusic != null && localMusic != persistentMusic)
            {
                Destroy(localMusic);
            }
        }
    }

    void Start()
    {
        // Reseta o contador de estrelas coletadas para a nova fase
        estrelasColetadas = 0;
        
        // Conta quantas estrelas existem na fase
        GameObject[] estrelas = GameObject.FindGameObjectsWithTag("estrela");
        totalEstrelas = estrelas.Length;
        
        Debug.Log("Total de estrelas na fase: " + totalEstrelas);
    }
    
    public void ColetarEstrela()
    {
        estrelasColetadas++;
        Debug.Log("Estrelas coletadas: " + estrelasColetadas + " / " + totalEstrelas);
        
        // Se coletou todas as estrelas, troca de fase
        if (estrelasColetadas >= totalEstrelas)
        {
            TrocarFase();
        }
    }
    
    void TrocarFase()
    {
        Debug.Log("Todas as estrelas coletadas! Trocando de fase...");
        
        // Pega o nome da cena atual
        string cenaAtual = SceneManager.GetActiveScene().name;
        
        // Extrai o número da fase do nome (ex: "fase0" -> 0, "fase1" -> 1)
        Match match = Regex.Match(cenaAtual, @"fase(\d+)");
        if (match.Success)
        {
            int numeroFaseAtual = int.Parse(match.Groups[1].Value);
            int proximaFase = numeroFaseAtual + 1;
            string nomeProximaFase = "fase" + proximaFase;
            
            // Tenta carregar a próxima fase pelo nome
            try
            {
                SceneManager.LoadScene(nomeProximaFase);
                Debug.Log("Carregando fase: " + nomeProximaFase);
            }
            catch
            {
                Debug.Log("Fase " + nomeProximaFase + " não encontrada! Jogo completo!");
                // Aqui você pode adicionar lógica de fim de jogo
            }
        }
        else
        {
            Debug.LogWarning("Nome da cena atual não segue o padrão 'faseX'. Tentando carregar próxima cena pelo índice...");
            // Fallback: tenta pelo índice se o nome não seguir o padrão
            int cenaAtualIndex = SceneManager.GetActiveScene().buildIndex;
            int proximaCena = cenaAtualIndex + 1;
            
            if (proximaCena < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(proximaCena);
            }
            else
            {
                Debug.Log("Não há mais fases! Jogo completo!");
            }
        }
    }
}

