using UnityEngine;

public class ParedeDaMorte : MonoBehaviour
{
    [Header("Velocidade da Parede")]
    public float velocidade = 4f;

    private Rigidbody2D rb;
    private Animator anim;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        if (anim != null)
        {
            anim.SetBool("isRun", true);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(velocidade, 0f);
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            PlayerController player = col.GetComponent<PlayerController>();
            if (player != null)
            {
                Debug.Log("A Parede te pegou!");
                player.Morrer();
                velocidade = 0; 
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}