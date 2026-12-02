using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healthChange = 1;
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        Rigidbody2D body = other.attachedRigidbody;
        if (body == null || !body.TryGetComponent(out PlayerHealth health))
            return;

        if (!health.ApplyChange(healthChange))
            return;

        collected = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
