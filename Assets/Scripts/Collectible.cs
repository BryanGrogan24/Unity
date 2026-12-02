using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class Collectible : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (collected || body == null || !body.TryGetComponent(out PlayerHealth player))
            return;

        collected = true;
        player.CollectCoin();
        MusicManager.PlayCoin();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
