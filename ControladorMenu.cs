using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text recordeText;

    private void Start()
    {
        float recorde = GerenciarRecorde.GetRecordeTempoDePartida();
        if (recorde > 0)
        {
            recordeText.text = "Best Time:" +recorde.ToString("00") + "s";
        }
        else
        {
            recordeText.text = "Nenhum recorde registrado";
        }
    }
    public void IniciarJogo()
    {
        SceneManager.LoadScene(1);

    }
    public void SairDoJogo()
    {
        Application.Quit();
    }
}
