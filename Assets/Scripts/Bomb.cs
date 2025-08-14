// Bomb.cs
using UnityEngine;

public class Bomb : MonoBehaviour
{
    bool triggered = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        if (other.CompareTag("Player"))
        {
            triggered = true;

            if (SFXManager.instance != null)
                SFXManager.instance.PlayBombHit();

            GameManager.I.TriggerGameOver();
            Destroy(gameObject);
        }
    }
}
