using UnityEngine;
using UnityEngine.Events;

public class ColetarDiamantes : MonoBehaviour
{
    [SerializeField] private int diamantesColetados;
    [SerializeField] private PlayerUI playerUI;
    [SerializeField] UnityEvent onFimdeJogo;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Diamante")
        {
            Item diamante = hit.gameObject.GetComponent<Item>();
            if(diamante.ItemColetado == false)
            {
                diamante.ItemColetado = true;

                diamantesColetados++;
                playerUI.AtualizarDiamantesColetados(diamantesColetados, 5);
                Destroy(hit.gameObject);

            }
            if (diamantesColetados >= 5)
            {
                onFimdeJogo.Invoke();
                
            }
        }
    }

}

