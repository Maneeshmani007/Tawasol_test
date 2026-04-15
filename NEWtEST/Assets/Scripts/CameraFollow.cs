using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Mode")]
    [SerializeField] bool isGhostCamera = false; // 🔥 true = follow ghost, false = follow player

    [Header("References")]
    Transform target;

    [Header("Position Settings")]
    [SerializeField] Vector3 offset = new Vector3(0, 6, -12);
    [SerializeField] float smoothSpeed = 5f;

    [Header("Axis Lock")]
    [SerializeField] bool lockX = true;
    [SerializeField] bool lockY = false;
    [SerializeField] bool lockZ = false;

    [Header("Rotation Settings")]
    [SerializeField] bool lookAtTarget = true;
    [SerializeField] float rotationSpeed = 5f;

    Vector3 velocity = Vector3.zero;

    private void Start()
    {
        AssignTarget();
    }

    void AssignTarget()
    {
        if (GameManager.inst == null)
        {
            Debug.LogError("GameManager not found!");
            return;
        }

        if (isGhostCamera)
        {
            target = GameManager.inst.GetGhostTransform();
        }
        else
        {
            target = GameManager.inst.GetPlayerTransform();
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            AssignTarget(); // 🔥 retry if spawned later
            return;
        }

        FollowPosition();
        HandleRotation();
    }

    void FollowPosition()
    {
        Vector3 targetPos = target.position + offset;

        if (lockX) targetPos.x = transform.position.x;
        if (lockY) targetPos.y = transform.position.y;
        if (lockZ) targetPos.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPos,
            ref velocity,
            1f / smoothSpeed
        );
    }

    void HandleRotation()
    {
        if (!lookAtTarget) return;

        Vector3 direction = target.position - transform.position;
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}