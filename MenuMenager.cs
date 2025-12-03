using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMenager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private string nomeLevel;
    public void Jogar()
    {
        SceneManager.LoadScene(nomeLevel);
    }

    // Update is called once per frame
    public void SairJogo()
    {
        Debug.Log("Sair do jogo");
        Application.Quit();
    }
}
