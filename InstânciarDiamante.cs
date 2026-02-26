using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class InstânciarDiamante : MonoBehaviour
{
    [SerializeField] private GameObject diamantePrefab;
    private int TotalDiamantes = 5;
    [SerializeField]private Transform[] pontosdeSpawn;
    void Start()
    {
        for (int i = 0; i < TotalDiamantes; i++)
        {
            int RandomIndex = Random.Range(0, pontosdeSpawn.Length); //Gerar um indice aleatório para escolher um ponto de spawn
            Instantiate(diamantePrefab,pontosdeSpawn[RandomIndex].position, Quaternion.identity); //Quaternion.identity -> Sem rotação
        }
      

    }
}



