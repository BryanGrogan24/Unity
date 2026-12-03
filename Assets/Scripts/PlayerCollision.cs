using UnityEngine;

[RequireComponent(typeof(PlayerHealth))]
public sealed class PlayerCollision : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
            GetComponent<PlayerHealth>().HitObstacle();
    }
}
