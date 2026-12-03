using UnityEngine;

[DisallowMultipleComponent]
public sealed class MusicManager : MonoBehaviour
{
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip death;

    private static MusicManager instance;
    private AudioSource source;

    private void Awake()
    {
        instance = this;
        if (!TryGetComponent(out source))
            source = gameObject.AddComponent<AudioSource>();

        if (source.clip == null)
            source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public static void PlayJump()
    {
        if (instance != null)
            instance.Play(instance.jump);
    }

    public static void PlayCoin()
    {
        if (instance != null)
            instance.Play(instance.coin);
    }

    public static void PlayDeath()
    {
        if (instance != null)
            instance.Play(instance.death);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
            source.PlayOneShot(clip, 0.85f);
    }
}
