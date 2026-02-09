using UnityEngine;

public class DimensionManager : MonoBehaviour
{
    public GameObject worldA;
    public GameObject worldB;

    // NOWE: Miejsce na efekt
    public ParticleSystem glitchEffect;

    private bool isWorldA = true;

    void Start()
    {
        UpdateWorlds();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            // NOWE: Odpal efekt przy ka¿dej zmianie
            if (glitchEffect != null) glitchEffect.Play();

            isWorldA = !isWorldA;
            UpdateWorlds();
        }
    }

    void UpdateWorlds()
    {
        worldA.SetActive(isWorldA);
        worldB.SetActive(!isWorldA);
    }
}