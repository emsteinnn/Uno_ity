using UnityEngine;

public class CursorClickFX : MonoBehaviour
{
    public ParticleSystem clickParticles;
    private Camera mainCamera;
    public AudioSource clickSource;

    // Define your four possible colors
    private Color[] clickColors = new Color[]
    {
        Color.red,
        Color.green,
        Color.yellow,
        Color.blue
    };

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;
            mousePos.z = 1f; // Distance from camera
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);

            // Move particle system to cursor position
            clickParticles.transform.position = worldPos;

            // Choose a random color
            Color chosenColor = clickColors[Random.Range(0, clickColors.Length)];

            // Set the particle start color
            var main = clickParticles.main;
            main.startColor = chosenColor;

            // Play the particles
            clickParticles.Play();
            clickSource.Play();
        }
    }
}
