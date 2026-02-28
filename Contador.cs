using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Contador : MonoBehaviour
{

    [SerializeField] private PlayerUI playerUI;
    private float contador;

    void Update()

    {
        contador += Time.deltaTime;
        playerUI.AtualizarContador(contador);   
    }
    public void SalvarResultado()
    {
        GerenciarRecorde.SalvarTempodePartida(contador);//Métodos Estáticos são utilizados quando não depedem de uma instância da classe para serem chamados, ou seja, compartilhados em todas aplicação.
    }
}



