using UnityEngine;

// Attach this to the Newspaper prefab
public class Newspaper : MonoBehaviour
{
    public int scoreOnHit = 1;
    public AudioClip hitSound;
    public GameObject hitEffectPrefab; // optional particle effect

    void OnCollisionEnter(Collision collision)
    {
        // If we hit an apartment (floors were tagged "Apartment")
        if (collision.collider.CompareTag("Apartment"))
        {
            Debug.Log("Paper hit apartment: " + collision.collider.name);

            // Play effect
            if (hitEffectPrefab != null)
            {
                Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            }

            // Play sound
            if (hitSound != null)
                AudioSource.PlayClipAtPoint(hitSound, transform.position);

            // Add score (uses your GameManager)
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AddScore(scoreOnHit);
            }

            // Destroy the paper
            Destroy(gameObject);
        }
        else
        {
            // Optionally, if it hits ground or other object, destroy after slight delay
            // Destroy(gameObject, 2f);
        }
    }
}
