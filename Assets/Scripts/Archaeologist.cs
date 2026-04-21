using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para reiniciar si pierde todo
using System.Collections; // Necesario para usar Corrutinas

public class Archaeologist : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jumpForce = 15f;

    [Header("Referencias de Componentes")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer render;
    [SerializeField] private Animator animator;

    [Header("Referencias de UI")]
    [SerializeField] private GameUIManager uiManager; // Buscaremos el manager de la UI

    [Header("Sistema de Vidas")]
    [SerializeField] private int maxHealth = 3;
    private int currentHealth;
    private Vector3 respawnPoint; // Punto donde aparecerá al morir

    [Header("Estado")]
    [SerializeField] private bool isGrounded = true;
    
    private float horizontalMovement;
    private bool isDead = false; // Bloquea el movimiento al morir

    void Start()
        {
            currentHealth = maxHealth;
            respawnPoint = transform.position; // El punto inicial es donde empiezas el nivel
        }

    void Update()
    {
        if (isDead) return; // Si está muerto, no puede moverse ni saltar

        // Capturar entrada de movimiento
        horizontalMovement = Input.GetAxisRaw("Horizontal");

        // Lógica de salto: Solo si presiona espacio Y está tocando el suelo
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false; 
        }
    }

    void FixedUpdate()
    {
        if (isDead) 
        {
            rb.linearVelocity = Vector2.zero; // Se detiene al morir
            return;
        }

        // Aplicar movimiento horizontal
        rb.linearVelocity = new Vector2(horizontalMovement * speed, rb.linearVelocity.y);

        // --- ANIMACIONES ---
        
        // 1. Caminar: usamos el valor absoluto para que 1 o -1 activen la animación
        animator.SetInteger("walking", Mathf.Abs((int)horizontalMovement));

        // 2. Salto: enviamos el estado de isGrounded invertido al parámetro "Jmp"
        animator.SetBool("Jmp", !isGrounded);

        // 3. Caída: enviamos la velocidad vertical al parámetro "FI"
        animator.SetFloat("Fl", rb.linearVelocity.y);

        // Giro del Sprite (Flip)
        if (horizontalMovement != 0)
        {
            render.flipX = horizontalMovement < 0;
        }
    }

    // Función para recibir daño (puedes llamarla desde un enemigo o trampa)
    public void TakeDamage(int damage)
        {
            if (isDead) return; // Evita recibir daño si ya está muerto

            currentHealth -= damage;
            Debug.Log("Vidas restantes: " + currentHealth);

            if (currentHealth <= 0)
            {
                StartCoroutine(DeathSequence());
            }
            else
            {
                // Opcional: Podrías teletransportarlo al respawn con cada golpe o solo al morir
                Respawn();
            }
        }

    IEnumerator DeathSequence()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero; 
        rb.simulated = false; 

        animator.SetTrigger("Die"); 

        // Esperamos un poco para que se vea la animación de caer
        yield return new WaitForSeconds(1.5f); 

        // Mostramos la pantalla con el botón
        if (uiManager != null)
        {
            uiManager.ShowDeathScreen();
        }
        
        // NOTA: Ya NO llamamos a RestartGame() aquí, 
        // ahora esperamos a que el jugador pulse el botón.
    }

    void Respawn()
    {
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
        // Aquí podrías restar una vida visualmente
    }

    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Detección de suelo
    void OnCollisionStay2D(Collision2D collision)
    {
        // Verifica que el objeto tenga el Tag "Jumpable"
        if (collision.gameObject.CompareTag("Jumpable"))
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                // Si el contacto es por arriba (normal.y positivo), estamos en el suelo
                if (collision.GetContact(i).normal.y > 0.5f)
                {
                    isGrounded = true;
                }
            }
        }
    }

    // --- DETECCIoN TRAMPAS ---
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap")) // Si toca algo con Tag "Trap"
        {
            TakeDamage(1);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Jumpable"))
        {
            isGrounded = false;
        }
    }
}