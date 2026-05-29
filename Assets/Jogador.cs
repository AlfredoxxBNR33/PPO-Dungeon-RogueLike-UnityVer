using UnityEngine;

public class Jogador : MonoBehaviour
{
    public float velocidade = 5f;
    private Rigidbody2D rb;
    private Vector2 movimento;
    private Vector2 ultimaDirecao = Vector2.down;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // CAPTURA DO INPUT (as 4 direções)
        float inputHorizontal = Input.GetAxisRaw("Horizontal");  // A/D ou Setas
        float inputVertical = Input.GetAxisRaw("Vertical");      // W/S ou Setas

        // CRIA O VETOR DE MOVIMENTO
        movimento = new Vector2(inputHorizontal, inputVertical).normalized;

        // Se está se movendo, atualiza a última direção
        if (movimento != Vector2.zero)
        {
            ultimaDirecao = movimento;
            anim.SetBool("isMovendo", true);
        }
        else
        {
            anim.SetBool("isMovendo", false);
        }

        // Atualiza os parâmetros de animação
        anim.SetFloat("xMovimento", ultimaDirecao.x);
        anim.SetFloat("yMovimento", ultimaDirecao.y);

        // DEBUG - Veja isso na console
        Debug.Log($"X: {ultimaDirecao.x} | Y: {ultimaDirecao.y}");
    }

    void FixedUpdate()
    {
        // APLICA O MOVIMENTO ao personagem
        rb.linearVelocity = movimento * velocidade;
    }
}