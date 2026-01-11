using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputPlayer : MonoBehaviour
{
    public float speed = 10f;
    public float jumpImpulse = 10f;

    [Header("Input System")]
    public InputActionAsset inputActions;

    [Header("Ground Detection")]
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private InputAction move2D;
    private InputAction jumpAction;

    private bool canJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        var playerMap = inputActions.FindActionMap("Player", true);
        playerMap.Enable();

        move2D = playerMap.FindAction("2DMove", true);
        jumpAction = playerMap.FindAction("Jump", true);
    }

    void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    void FixedUpdate()
    {
        Vector2 input = move2D.ReadValue<Vector2>();

        rb.AddForce(new Vector2(input.x * speed, 0f), ForceMode2D.Force);

        // BATASI KECEPATAN HORIZONTAL
        float maxSpeed = 6f;
        if (Mathf.Abs(rb.linearVelocity.x) > maxSpeed)
        {
            rb.linearVelocity = new Vector2(
                Mathf.Sign(rb.linearVelocity.x) * maxSpeed,
                rb.linearVelocity.y
            );
        }
    }

    void Update()
    {
        // 🔼 JUMP SEKALI
        if (jumpAction.WasPerformedThisFrame() && canJump)
        {
            canJump = false;
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
        }
    }

    // 🧱 DETEKSI GROUND PAKAI NORMAL COLLISION
    void OnCollisionStay2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            foreach (ContactPoint2D contact in collision.contacts)
            {
                if (contact.normal.y > 0.5f)
                {
                    canJump = true;
                    return;
                }
            }
        }
    }
}
