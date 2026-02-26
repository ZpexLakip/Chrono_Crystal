using UnityEngine;
using UnityEngine.Events;


public class VidaPlayer : MonoBehaviour
{
    [SerializeField] private float vidaAtual = 100f;
    private UnityEvent onFimdeJogo;
    private Animator animator;
    [SerializeField] private PlayerUI playerUI;

    void Start()
    {
    
        animator = GetComponent<Animator>();
    }

    public void TomarDano(float danoRecebido)
    {
        vidaAtual -= danoRecebido;
        Debug.Log("Player perdeu vida! Restam: " + vidaAtual);

            if (vidaAtual <= 0)
            {
                playerUI.MostrarGameOver();
                Destroy(gameObject);
                onFimdeJogo.Invoke();
            }
  
        
        
    }    
}
