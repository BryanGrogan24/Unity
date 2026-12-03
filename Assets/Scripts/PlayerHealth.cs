using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;

    [SerializeField] private float fallDeathY = -7f;

    public int CurrentHealth { get; private set; }
    public int MaxHealth => maxHealth;
    public int Coins { get; private set; }
    public int Score { get; private set; }
    public int Falls { get; private set; }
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

    public void CollectCoin(int points)
    {
        Coins++;
        Score += points;
    }

    public void HitObstacle()
    {
        if (CurrentHealth == 0)
            return;

        CurrentHealth = 0;
        respawnPending = true;
    }

    private void FixedUpdate()
    {
        if (!respawnPending && body.position.y < fallDeathY)
        {
            Falls++;
            ApplyChange(-1);
            if (!respawnPending)
            {
                body.position = spawnPosition;
                body.linearVelocity = Vector2.zero;
            }
        }

        if (!respawnPending)
            return;

        MusicManager.PlayDeath();
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        enabled = false;
        Died?.Invoke();
    }
}
