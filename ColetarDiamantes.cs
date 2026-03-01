using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public class ColetarDiamantes : MonoBehaviour
{
    [SerializeField] private int diamantesColetados;
    [SerializeField] private PlayerUI playerUI;
    [SerializeField] UnityEvent onFimdeJogo;
    [SerializeField] private AudioSource DimaAudioSource;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "Diamante")
        {
            Item diamante = hit.gameObject.GetComponent<Item>();
            if (diamante.ItemColetado == false)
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
            DimaAudioSource.Play();
        }
    }
}

