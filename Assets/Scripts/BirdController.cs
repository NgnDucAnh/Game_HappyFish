using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f; // Tốc độ di chuyển của chim
    [SerializeField] private bool autoMove = false; // Điều khiển tự động hay không
    [SerializeField] private float patrolDistance = 5f; // Khoảng cách chim bay

    private Rigidbody2D rb;
    private float direction = 1f; // Hướng bay: 1 = phải, -1 = trái
    private Vector3 startPos; // Vị trí bắt đầu

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float moveInput = 0f;

        if (autoMove)
        {
            // Nếu autoMove bật, di chuyển tự động
            moveInput = direction;

            // Tính khoảng cách đã di chuyển từ vị trí ban đầu
            float distanceMoved = transform.position.x - startPos.x;

            if ((direction > 0 && distanceMoved >= patrolDistance) || 
                (direction < 0 && distanceMoved <= -patrolDistance))
            {
                // Đảo hướng bay
                direction *= -1f;
            }
        }
        else
        {
            // Nếu không bật autoMove, chim sẽ di chuyển theo input của người chơi
            moveInput = Input.GetAxis("Horizontal");
        }

        // Gán vận tốc cho Rigidbody2D, chỉ điều khiển chuyển động ngang
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Quay đầu chim theo hướng bay
        if (moveInput > 0 || direction > 0)
            transform.localScale = new Vector3(1, 1, 1); // Bay sang phải
        else if (moveInput < 0 || direction < 0)
            transform.localScale = new Vector3(-1, 1, 1); // Bay sang trái
    }
}
