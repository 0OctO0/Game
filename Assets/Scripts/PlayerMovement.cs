using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;

    private Rigidbody rb;
    private PlayerControls controls;
    private Vector2 moveInput;
    private Vector2 lastNonZeroInput = Vector2.right; // fallback facing direction
    private bool isDashing = false;
    private bool canDash = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controls = new PlayerControls();

        controls.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        controls.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;

        controls.Gameplay.Dash.performed += ctx => TryDash();
    }

    void OnEnable() => controls.Enable();
    void OnDisable() => controls.Disable();

    void Update()
    {
        if (moveInput != Vector2.zero)
            lastNonZeroInput = moveInput;
    }

    void FixedUpdate()
    {
        if (isDashing) return; // skip normal movement while dashing

        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y) * speed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
    }

    void TryDash()
    {
        if (!canDash || isDashing) return;

        Vector2 dashDir = moveInput != Vector2.zero ? moveInput : lastNonZeroInput;
        StartCoroutine(DoDash(dashDir.normalized));
    }

    IEnumerator DoDash(Vector2 dir)
    {
        isDashing = true;
        canDash = false;

        Vector3 dashVelocity = new Vector3(dir.x, 0f, dir.y) * dashSpeed;
        rb.linearVelocity = new Vector3(dashVelocity.x, rb.linearVelocity.y, dashVelocity.z);

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        canDash = true;
    }
}