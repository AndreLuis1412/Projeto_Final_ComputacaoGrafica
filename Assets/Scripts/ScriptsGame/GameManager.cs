using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Interface")]
    public TextMeshProUGUI textoScore;
    public GameObject painelGameOver;

    [Header("Vitória")]
    public int moedasNecessarias = 45;
    public GameObject painelVitoria;

    private int pontuacaoAtual = 0;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    public void AdicionarPontos(int quantidade)
    {
        pontuacaoAtual += quantidade;
        if (textoScore != null) textoScore.text = "Score: " + pontuacaoAtual.ToString();

        if (pontuacaoAtual >= moedasNecessarias)
        {
            MostrarVitoria();
        }
    }

    public void MostrarGameOver()
    {
        if (painelGameOver != null)
        {
            painelGameOver.SetActive(true); 
        }
    }

    public void MostrarVitoria()
    {
        Time.timeScale = 0f; // pausa o jogo
        if (painelVitoria != null)
        {
            painelVitoria.SetActive(true);
        }
    }


    public void ReiniciarJogo()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void SairDoJogo()
    {
        Application.Quit();
    }
}