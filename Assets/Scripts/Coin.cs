// Coin.cs
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] int points = 10;   // +10 per coin

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.I.AddScore(points);

            if (SFXManager.instance != null)
                SFXManager.instance.PlayCoinHit();

            Destroy(gameObject);
        }
    }
}
