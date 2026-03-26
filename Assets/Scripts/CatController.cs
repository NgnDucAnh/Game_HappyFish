using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private bool autoMove = false;
    [SerializeField] private float patrolDistance = 3f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    private bool isGrounded;
    private Rigidbody2D rb;
    private float direction = 1f; // 1 = phải, -1 = trái
    private Vector3 startPos;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    private void HandleMovement()
    {
        float moveInput = 0f;

        if (autoMove)
        {
            moveInput = direction;
            

            // Tính khoảng cách đã di chuyển
            float distanceMoved = transform.position.x - startPos.x;

            if ((direction > 0 && distanceMoved >= patrolDistance) ||
                (direction < 0 && distanceMoved <= -patrolDistance))
            {
                // Đảo hướng
                direction *= -1f;
                Flip();

                // Reset lại điểm bắt đầu để không bị quay tại chỗ
                startPos = transform.position;
            }
        }
        else
        {
            moveInput = Input.GetAxis("Horizontal");
            if (moveInput != 0) Flip(moveInput);
        }

        // Gán vận tốc ở đây thôi, không lặp lại bên ngoài
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    private void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (!autoMove && Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private void Flip(float moveInput = 0)
    {
        if (moveInput > 0 || direction > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0 || direction < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }
}
