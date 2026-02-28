using UnityEngine;

public class GerenciarRecorde : MonoBehaviour
{
    public static void SalvarTempodePartida(float tempo)
    {
        float recordeAtual = PlayerPrefs.GetFloat("TempodePartida");
            if (recordeAtual > 0)
        {
            if (tempo < recordeAtual)
            {
                PlayerPrefs.SetFloat("TempodePartida", tempo);
            }
        }
        else
        {
            PlayerPrefs.SetFloat("TempodePartida", tempo);
        }
    }
    public static float GetRecordeTempoDePartida ()
    {
        return PlayerPrefs.GetFloat("TempodePartida");
    }
}
