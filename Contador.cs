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
}

