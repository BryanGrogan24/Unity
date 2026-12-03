using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Collectible : MonoBehaviour
{
    [SerializeField, Min(1)] private int points = 10;
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (collected || body == null || !body.TryGetComponent(out PlayerHealth player))
            return;

        collected = true;
        player.CollectCoin(points);
        MusicManager.PlayCoin();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
