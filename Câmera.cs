using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Câmera : MonoBehaviour
{

    public Transform jogador;
    public float sensibilidade = 1f;
    private Vector3 distanciaInicial;

    void Start()
    {
        if (jogador != null)
        {
            distanciaInicial = transform.position - jogador.position;
        }
    }

    void LateUpdate()
    {
        if (jogador == null) return;

        transform.position = jogador.position + (jogador.rotation * distanciaInicial);
        transform.rotation = jogador.rotation;
    }
}