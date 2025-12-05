using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    [SerializeField] private float velocidadeAndar = 5f;
    [SerializeField] private float velocidadeCorrer = 8f;
    [SerializeField] private float forcaPulo = 10f;

    [Header("Configurações de Chão")]
    [SerializeField] private Transform verificadorChao; 
    [SerializeField] private float raioVerificacao = 0.2f;
    [SerializeField] private LayerMask layerChao; 

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;

    private bool estaNoChao;
    private bool estaCorrendo;
    private bool estaMorto = false;

    // Nomes dos Parâmetros do Animator (Devem ser iguais aos que criaremos na Unity)
    private readonly string PARAM_SPEED = "Speed";
    private readonly string PARAM_IS_JUMPING = "IsJumping";
    private readonly string PARAM_DIE = "Die";

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (estaMorto) return; 

        CheckInputs();
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        if (estaMorto)
        {
            rb.linearVelocity = Vector2.zero; 
            return;
        }

        Move();
        CheckGround();
    }

    void CheckInputs()
    {
        // Pulo (Barra de Espaço)
        if (Input.GetButtonDown("Jump") && estaNoChao)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
        }

        // Segurar Shift para correr
        estaCorrendo = Input.GetKey(KeyCode.LeftShift);
    }

    void Move()
    {
        float inputHorizontal = Input.GetAxisRaw("Horizontal"); 

        // Define a velocidade atual baseada se está segurando Shift ou não
        float velocidadeAtual = estaCorrendo ? velocidadeCorrer : velocidadeAndar;

        rb.linearVelocity = new Vector2(inputHorizontal * velocidadeAtual, rb.linearVelocity.y);

        if (inputHorizontal > 0)
            spriteRenderer.flipX = false;
        else if (inputHorizontal < 0)
            spriteRenderer.flipX = true;
    }

    void CheckGround()
    {
        estaNoChao = Physics2D.OverlapCircle(verificadorChao.position, raioVerificacao, layerChao);
    }

    void UpdateAnimations()
    {
        float velocidadeHorizontal = Mathf.Abs(rb.linearVelocity.x);
        anim.SetFloat(PARAM_SPEED, velocidadeHorizontal);

        anim.SetBool(PARAM_IS_JUMPING, !estaNoChao);
    }

    public void Morrer()
    {
        if (!estaMorto)
        {
            estaMorto = true;
            anim.SetTrigger("Die"); 
            rb.linearVelocity = Vector2.zero; 

            GameManager.instance.MostrarGameOver();

            this.enabled = false;

            Debug.Log("O Jogador Morreu!");
        }
    }

    void OnDrawGizmosSelected()
    {
        if (verificadorChao != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(verificadorChao.position, raioVerificacao);
        }
    }
}