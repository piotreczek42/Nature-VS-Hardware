using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 3f;

    private float startX;
    private int direction = 1;
    private Rigidbody2D rb; // Dodajemy odwo³anie do fizyki

    void Start()
    {
        startX = transform.position.x;
        rb = GetComponent<Rigidbody2D>(); // Pobieramy komponent
    }

    void Update()
    {
        // Zamiast Translate, u¿ywamy prêdkoœci fizycznej (tak jak w Playerze)
        // Dziêki temu unikamy konfliktów z koliderami
        rb.linearVelocity = new Vector2(speed * direction, rb.linearVelocity.y);

        // Logika zawracania (bez zmian)
        if (transform.position.x > startX + distance)
        {
            direction = -1;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else if (transform.position.x < startX - distance)
        {
            direction = 1;
            transform.localScale = new Vector3(1, 1, 1);
        }
    }
}