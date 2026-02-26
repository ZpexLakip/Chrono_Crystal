using UnityEngine;
using TMPro;


public class PlayerUI : MonoBehaviour
{
    [SerializeField] private TMP_Text DiamantesColetadosText;
    [SerializeField] private TMP_Text ContadorText;
    [SerializeField] private TMP_Text ContadorFimDeJogoText;
    [SerializeField] private GameObject PainelFimDeJogo;
    [SerializeField] private TMP_Text ContadorGameOverText; 
    [SerializeField] private GameObject PainelGameOver;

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


}
