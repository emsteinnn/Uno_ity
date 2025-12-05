using UnityEngine;

/// <summary>
/// Manages particle effects throughout the game
/// Earns: Particle Systems (5 points!)
/// </summary>
public class ParticleEffectsManager : MonoBehaviour
{
    public static ParticleEffectsManager Instance;

    [Header("Particle Systems")]
    public ParticleSystem cardPlayEffect;      // Plays when card is played
    public ParticleSystem winCelebration;      // Plays when player wins
    public ParticleSystem drawCardEffect;      // Plays when drawing cards

    [Header("Spawn Positions")]
    public Transform cardPlayPosition;         // Where to spawn card play effect (usually discard pile)
    public Transform winPosition;              // Where to spawn win effect (center screen)
    public Transform drawPosition;             // Where to spawn draw effect (draw pile)

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Play sparkle/flash effect when a card is played
    /// </summary>
    public void PlayCardEffect(Vector3 position)
    {
        if (cardPlayEffect != null)
        {
            // Use provided position or default to cardPlayPosition
            Vector3 spawnPos = position != Vector3.zero ? position : 
                              (cardPlayPosition != null ? cardPlayPosition.position : Vector3.zero);
            
            ParticleSystem effect = Instantiate(cardPlayEffect, spawnPos, Quaternion.identity);
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
            
            Debug.Log("✨ Card play particle effect spawned!");
        }
    }

    /// <summary>
    /// Play celebration effect when player wins
    /// </summary>
    public void PlayWinEffect()
    {
        if (winCelebration != null)
        {
            Vector3 spawnPos = winPosition != null ? winPosition.position : Vector3.zero;
            
            ParticleSystem effect = Instantiate(winCelebration, spawnPos, Quaternion.identity);
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
            
            Debug.Log("🎉 Win celebration particle effect spawned!");
        }
    }

    /// <summary>
    /// Play effect when drawing cards
    /// </summary>
    public void PlayDrawEffect(Vector3 position)
    {
        if (drawCardEffect != null)
        {
            Vector3 spawnPos = position != Vector3.zero ? position : 
                              (drawPosition != null ? drawPosition.position : Vector3.zero);
            
            ParticleSystem effect = Instantiate(drawCardEffect, spawnPos, Quaternion.identity);
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
            
            Debug.Log("📥 Draw card particle effect spawned!");
        }
    }

    /// <summary>
    /// Play effect at a specific world position
    /// </summary>
    public void PlayEffectAtPosition(ParticleSystem particlePrefab, Vector3 position)
    {
        if (particlePrefab != null)
        {
            ParticleSystem effect = Instantiate(particlePrefab, position, Quaternion.identity);
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }
    }
}
