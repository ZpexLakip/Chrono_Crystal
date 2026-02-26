using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class VidaInimigo : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Transform[] pontosPatrulha;
    [SerializeField] private float distanciaDeteccao = 10f;
    [SerializeField] private float vidaAtual = 50;
    [SerializeField] private LayerMask camadaPlayer;
    [SerializeField] private float tempoEntreAtaques = 1f;
    [SerializeField] private float raioDoAtaque = 2.0f;
    [SerializeField] private Transform pontoDeOrigem; //Objeto vazio na ponta da espada
    [SerializeField] private float tempoDeEspera = 2f; // Quantos segundos ele fica parado
    private bool estaEsperando = false;
    private float proximoTempoDeAtaque = 1f;
    private Animator animator;
    private int indicePontoAtual = 0;
    private NavMeshAgent agent;

    public void TomarDano(float danoRecebido)
    {
        vidaAtual -= danoRecebido;
        Debug.Log("Inimigo perdeu vida! Restam: " + vidaAtual);


        if (vidaAtual <= 0)
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        animator.SetBool("Andar", true);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 2.0f, NavMesh.AllAreas))
        {
            agent.Warp(hit.position);
        }
    }
    public void DetectarPlayer()
    {
        float distancia = Vector3.Distance(transform.position, player.position);

        if (distancia <= distanciaDeteccao)
        {
            Patrulhar();
        }
        else
        {
            Perseguir();
        }
    }


    private void Perseguir()
    {
        agent.SetDestination(player.position);
        animator.SetBool("Andar", true);
    
    }

    private void Patrulhar()
    {
        if (pontosPatrulha.Length == 0 || agent == null || estaEsperando) return;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(pontosPatrulha[indicePontoAtual].position);

            
            animator.SetBool("Andar", agent.velocity.magnitude > 0.1f);

           
            if (!agent.pathPending && agent.remainingDistance < 1.5f)
            {
                StartCoroutine(EsperarNoPonto());
            }
        }
    }

    IEnumerator EsperarNoPonto()
    {
        estaEsperando = true;
        agent.isStopped = true; 
        animator.SetBool("Andar", false); 

        Debug.Log("Esperando...");
        yield return new WaitForSeconds(tempoDeEspera);

       
        indicePontoAtual = Random.Range(0, pontosPatrulha.Length);

        agent.isStopped = false;
        estaEsperando = false;
        Debug.Log("Indo para o próximo ponto!");
    }

    void Update()
    {
        float distancia = Vector3.Distance(transform.position, player.position);

        if (distancia <= distanciaDeteccao)
        {
            if (distancia <= raioDoAtaque)
            {
                animator.SetBool("Andar", false);
                transform.LookAt(new Vector3(player.position.x, transform.position.y, player.position.z));

                if (Time.time >= proximoTempoDeAtaque)
                {
                    AtacarPlayer();
                    proximoTempoDeAtaque = Time.time + tempoEntreAtaques;
                }
            }
            else
            {
                Perseguir();
            }
        }
        else
        {
            Patrulhar();
        }
    }
    public void AtacarPlayer()
    {
        animator.SetTrigger("Atacar");

        // Detecção física do player
        Collider[] playerAtingidos = Physics.OverlapSphere(pontoDeOrigem.position, raioDoAtaque, camadaPlayer);

        foreach (Collider hit in playerAtingidos)
        {
            if (hit.CompareTag("Player"))
            {
                VidaPlayer vida = hit.GetComponent<VidaPlayer>();
                if (vida != null)
                {
                    vida.TomarDano(20);
                }
            }
        }
    }
}