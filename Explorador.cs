using UnityEngine;

public class Explorador : MonoBehaviour
{
    private CharacterController characterController;
    private Animator animator;
    private Transform cameraTransform;

    [Header("Movimento")]
    [SerializeField] private float Velocidade = 5f;

    [Header("Pulo e Gravidade")]
    [SerializeField] private float alturaDoPulo = 2f;
    [SerializeField] private float gravidade = -9.81f;

    private float velocidadeVertical;
    [SerializeField] private AudioSource passosAudioSource;
    [SerializeField] private AudioClip[] passosAudioClip;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
      
        bool chaoFirme = characterController.isGrounded; //Detecta o terreno firmemente sob os pés do personagem

        if (!chaoFirme)
        {
            //Realoca o raio para detectar o chão
            chaoFirme = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.3f);
        }

        if (chaoFirme && velocidadeVertical < 0) //Gravidade
        {
        
            velocidadeVertical = -5f;
        }

        //MOVIMENTAÇÃO 
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        Vector3 direcaoEntrada = new Vector3(horizontal, 0f, vertical).normalized;

        if (direcaoEntrada.magnitude >= 0.1f)
        {
            //Onde olhar 
            float anguloAlvo = Mathf.Atan2(direcaoEntrada.x, direcaoEntrada.z) * Mathf.Rad2Deg + cameraTransform.eulerAngles.y;
            //Rotação suave
            float anguloSuave = Mathf.LerpAngle(transform.eulerAngles.y, anguloAlvo, Time.deltaTime * 5f);
            Quaternion rotacaoAlvo = Quaternion.Euler(0f, anguloSuave, 0f);
    
            transform.rotation = rotacaoAlvo;
            Vector3 direcaoMovimento = Quaternion.Euler(0f, anguloAlvo, 0f) * Vector3.forward;
            characterController.Move(direcaoMovimento.normalized * Velocidade * Time.deltaTime);
        }

        //Pular
        if (Input.GetKeyDown(KeyCode.Space) && chaoFirme)
        {
            velocidadeVertical = Mathf.Sqrt(alturaDoPulo * -2f * gravidade);
            animator.SetTrigger("Pular");
        }

        //GRAVIDADE
        velocidadeVertical += gravidade * Time.deltaTime;

        //MOVIMENTO VERTICAL
        Vector3 movimentoVertical = new Vector3(0f, velocidadeVertical, 0f);
        characterController.Move(movimentoVertical * Time.deltaTime);

        //ATUALIZA O ANIMATOR
        animator.SetBool("Andar", direcaoEntrada.magnitude >= 0.1f);
        animator.SetBool("NoChao", chaoFirme);
    }

    private void OnPassos()
    {
        int index = Random.Range(0, passosAudioClip.Length); //Vai sortear um áudio no Array, nesse caso, 0 - 9
        passosAudioSource.PlayOneShot(passosAudioClip[index]);

        
    }
}
