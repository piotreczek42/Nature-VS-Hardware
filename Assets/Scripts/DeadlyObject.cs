using UnityEngine;
using UnityEngine.SceneManagement;

public class DeadlyObject : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Jeœli dotknie nas gracz
        if (collision.CompareTag("Player"))
        {
            // Restart poziomu
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}