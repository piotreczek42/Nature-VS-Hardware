using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    // Wpisz w Unity nazwê nastêpnego poziomu (np. Level2)
    public string nextLevelName;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Jeœli wesz³a w nas postaæ gracza
        if (other.CompareTag("Player"))
        {
            Debug.Log("Wygrana! £adowanie poziomu...");
            SceneManager.LoadScene(nextLevelName);
        }
    }
}