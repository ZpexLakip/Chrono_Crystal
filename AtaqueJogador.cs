using UnityEngine;

public class AtaqueJogador : MonoBehaviour
{
    [SerializeField] private float tempoEntreAtaques = 0.5f;
    [SerializeField] private float raioDoAtaque = 2.0f;
    [SerializeField] private Transform pontoDeOrigem; //Objeto vazio na ponta da espada
    [SerializeField] private LayerMask camadaInimigo;
    private float ProximoTempoDeAtaque = 0.5f;
    private Animator animator;
    public void Update()
    {
        animator = GetComponent<Animator>();
        if (Input.GetKeyDown(KeyCode.E) && Time.time >= ProximoTempoDeAtaque)
        {
            Atacar();
            animator.SetTrigger("Atacar");
            ProximoTempoDeAtaque = Time.time + tempoEntreAtaques;

        }
    }
    public void Atacar()
    {
        // Dispara a animação logo no início do ataque
        animator.SetTrigger("Atacar");

        Collider[] inimigosAtingidos = Physics.OverlapSphere(pontoDeOrigem.position, raioDoAtaque, camadaInimigo);

        foreach (Collider hit in inimigosAtingidos)
        {
            if (hit.CompareTag("Inimigo"))
            {
                VidaInimigo vida = hit.GetComponent<VidaInimigo>();
                if (vida != null)
                {
                    vida.TomarDano(10);
                }
            }
        }
    }
}




