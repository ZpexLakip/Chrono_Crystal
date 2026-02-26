using UnityEngine;
using UnityEngine.Events;

public class ColetarDiamantes : MonoBehaviour
{
    [SerializeField] private int DiamantesColetados;
    [SerializeField] private PlayerUI playerUI;
    [SerializeField] UnityEvent onFimdeJogo;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Diamante")
        {
            DiamantesColetados++;
            playerUI.AtualizarDiamantesColetados(DiamantesColetados, 5); 
            Destroy(hit.gameObject);

        }
        if (DiamantesColetados >= 5)
        {
            onFimdeJogo.Invoke();
        }
    }

}
