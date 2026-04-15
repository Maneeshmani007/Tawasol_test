using UnityEngine;
using UnityEngine.InputSystem;

public struct PlayerState
{
    public Vector3 position;
    public bool isJumping;
    public float time;
}

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float forwardSpeed = 5f;
    public float jumpForce = 7f;

    [Header("Speed Scaling")]
    public float speedIncreasePerPoint = 0.25f;

    Rigidbody rb;
    Transform cachedTransform;

    bool isGrounded = true;
    bool alive = true;

    PlayerControls controls;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cachedTransform = transform;

        controls = new PlayerControls();

        // 🖱️ Mouse click (PC)
        controls.Player.Click.performed += ctx => TryJump();
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        if (!alive) return;

        // 📱 Touch input (Mobile)
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            TryJump();
        }

        SendState();

        // Death check
        if (cachedTransform.position.y < -5f)
        {
            Die();
        }
    }

    private void FixedUpdate()
    {
        if (!alive) return;

        MoveForward();
    }

    void MoveForward()
    {
        Vector3 forwardMove = cachedTransform.forward * forwardSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + forwardMove);
    }

    void TryJump()
    {
        if (!isGrounded) return;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    public void AddPoint()
    {
        forwardSpeed += speedIncreasePerPoint;
    }

    void SendState()
    {
        PlayerState state = new PlayerState
        {
            position = cachedTransform.position,
            isJumping = !isGrounded,
            time = Time.unscaledTime // 🔥 important for sync system
        };

        SyncManager.Instance.SendState(state);
    }

    public void Die()
    {
        alive = false;
        rb.linearVelocity = Vector3.zero;

        UIManager.Instance.GameOver(); // 🔥 trigger UI
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}