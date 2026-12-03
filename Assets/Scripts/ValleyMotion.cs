using UnityEngine;

public sealed class ValleyMotion : MonoBehaviour
{
    public Transform player;
    public Transform scenery;
    private Vector3 sceneryStart;

    private void Awake()
    {
        sceneryStart = scenery.position;
    }

    private void LateUpdate()
    {
        var position = transform.position;
        float target = Mathf.Clamp(player.position.x, -7f, 11f);
        position.x = Mathf.Lerp(position.x, target, 1f - Mathf.Exp(-6f * Time.deltaTime));
        transform.position = position;
        scenery.position = sceneryStart + Vector3.right * (position.x * 0.42f);
    }
}
