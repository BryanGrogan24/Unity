using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;

    [SerializeField] private float fallDeathY = -7f;

    public int CurrentHealth { get; private set; }
    public int Coins { get; private set; }
    public event System.Action Died;

    private Rigidbody2D body;
    private Vector2 spawnPosition;
    private bool respawnPending;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        spawnPosition = body.position;
        CurrentHealth = maxHealth;
    }

    public bool ApplyChange(int amount)
    {
        if (respawnPending)
            return false;

        int newHealth = Mathf.Clamp(CurrentHealth + amount, 0, maxHealth);
        if (newHealth == CurrentHealth)
            return false;

        CurrentHealth = newHealth;
        respawnPending = CurrentHealth == 0;
        return true;
    }

    public void CollectCoin()
    {
        Coins++;
    }

    private void FixedUpdate()
    {
        if (!respawnPending && body.position.y >= fallDeathY)
            return;

        MusicManager.PlayDeath();

        body.position = spawnPosition;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        CurrentHealth = maxHealth;
        respawnPending = false;
        Died?.Invoke();
    }

    private void OnGUI()
    {
        GUI.Box(new Rect(12, Screen.height - 44, 112, 32),
            $"Vida: {CurrentHealth} / {maxHealth}");
    }
}
