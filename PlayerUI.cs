using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text DiamantesColetadosText;
    [SerializeField] private TMP_Text ContadorText;
    [SerializeField] private TMP_Text ContadorFimDeJogoText;
    [SerializeField] private GameObject PainelFimDeJogo;
    [SerializeField] private TMP_Text ContadorGameOverText;
    [SerializeField] private GameObject PainelGameOver;
    [SerializeField] private GameObject PainelPause;
    public void AtualizarDiamantesColetados(int DiamantesColetados, int TotalDiamantes)
    {
        DiamantesColetadosText.text = DiamantesColetados + "/" + TotalDiamantes;
    }
    public void AtualizarContador(float tempo)
    {
        ContadorText.text = tempo.ToString("F2") + "s";
    }
    public void MostrarContadorFimDeJogo()
    {
        PainelFimDeJogo.SetActive(true);
        ContadorFimDeJogoText.text = ContadorText.text;

    }

    public void MostrarGameOver()
    {
        PainelGameOver.SetActive(true);
        ContadorGameOverText.text = ContadorText.text;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Time.timeScale = 0f;
            PainelPause.SetActive(true);
        }
    }
    public void VoltarParaPartida() { 
        {
            Time.timeScale = 1f;
            PainelPause.SetActive(false);
        }
    }  
     public void SairDoJogo()
    {
        SceneManager.LoadScene(0);
    }
}

