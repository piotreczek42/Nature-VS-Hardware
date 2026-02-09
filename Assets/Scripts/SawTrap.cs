using UnityEngine;
using UnityEngine.SceneManagement; // Potrzebne do restartowania poziomu

public class SawTrap : MonoBehaviour
{
    // Ta funkcja uruchamia siê, gdy coœ wejdzie w obszar Triggera
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Sprawdzamy, czy to, co wesz³o w pi³ê, to Gracz
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Gracz dotkn¹³ pi³y! Restart poziomu.");
            RestartLevel();
        }
    }

    void RestartLevel()
    {
        // Pobiera nazwê obecnej sceny i ³aduje j¹ od nowa
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}