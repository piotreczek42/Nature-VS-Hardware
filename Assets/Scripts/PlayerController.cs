using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 8f;
    public Transform groundCheck;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float horizontal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Sprawdzanie ziemi (mały okrąg pod nogami)
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        horizontal = Input.GetAxis("Horizontal"); // A/D lub Strzałki

        // Zostawiłem linearVelocity, skoro używasz nowej wersji Unity (Unity 6+)
        // Jeśli wyrzuci błąd, zmień 'linearVelocity' na 'velocity'
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);

        // Skok
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Obracanie grafiki
        if (horizontal > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (horizontal < 0) transform.localScale = new Vector3(-1, 1, 1);

        // Śmierć przez upadek w przepaść
        if (transform.position.y < -10f)
        {
            RestartLevel();
        }
    }

    // --- NOWA CZĘŚĆ: KOLIZJA Z WROGIEM ---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdź, czy obiekt, w który weszliśmy, ma Tag "Enemy"
        if (collision.CompareTag("Enemy"))
        {
            RestartLevel();
        }
    }

    // Funkcja pomocnicza do restartowania (żeby nie pisać tego samego 2 razy)
    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}