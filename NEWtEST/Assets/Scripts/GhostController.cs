using UnityEngine;

public class GhostController : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float smoothSpeed = 12f;

    [Header("Offset")]
    [SerializeField] float horizontalOffset = -2f;

    [Header("Startup Settings")]
    [SerializeField] float startFollowTime = 0.3f; // 🔥 no-delay duration

    Transform player;

    Vector3 targetPosition;
    bool useDelayedSync = false;

    float timer = 0f;

    public void Init()
    {
        player = GameManager.inst.GetPlayerTransform();
        timer = 0f;
        useDelayedSync = false;
    }

    private void Update()
    {
        if (!useDelayedSync)
        {
            FollowPlayerDirectly();
            HandleStartTimer();
        }
        else
        {
            FollowWithDelay();
        }
    }

    // 🔥 Phase 1: Instant follow (NO jitter)
    void FollowPlayerDirectly()
    {
        if (player == null) return;

        Vector3 offset = new Vector3(horizontalOffset, 0f, 0f);
        Vector3 target = player.position + offset;

        transform.position = target;
    }

    void HandleStartTimer()
    {
        timer += Time.deltaTime;

        if (timer >= startFollowTime)
        {
            useDelayedSync = true;
        }
    }

    // 🔥 Phase 2: Delayed ghost sync
    void FollowWithDelay()
    {
        if (SyncManager.Instance.TryGetState(out PlayerState state))
        {
            Vector3 offset = new Vector3(horizontalOffset, 0f, 0f);
            targetPosition = state.position + offset;

            transform.position = Vector3.Lerp(
                transform.position,
                targetPosition,
                Time.deltaTime * smoothSpeed
            );
        }
    }
}