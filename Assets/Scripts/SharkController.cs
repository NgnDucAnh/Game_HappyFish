using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // để load lại scene
using TMPro; // nếu dùng TextMeshPro cho countdown text

public class SharkController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform groundCheck;

    [Header("Death Settings")]
    [SerializeField] private float deathHeight = -10f; // Nếu rơi thấp hơn mức này thì chết
    [SerializeField] private GameObject deadPanel;
    [SerializeField] private GameObject revivePanel;
    [SerializeField] private float reviveCountdown = 10f;
    [SerializeField] private TMP_Text countdownText;

    private float currentCountdown;
    private bool isReviving = false;

    private Animator animator;
    private bool isGrounded;
    private bool isDead = false;
    private Rigidbody2D rb;
    private AudioManager audioManager;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        deadPanel.SetActive(false); // Ẩn panel chết lúc đầu
        revivePanel.SetActive(false); // Ẩn panel revive lúc đầu
        audioManager = FindAnyObjectByType<AudioManager>();
    }

    void Update()
    {
        if (isDead && isReviving)
        {
            currentCountdown -= Time.unscaledDeltaTime;
            

            if (countdownText != null)
            {
                countdownText.text = "Tiếp tục chơi trong: " + Mathf.CeilToInt(currentCountdown) + "s";
            }

            if (currentCountdown <= 0f)
            {
                ShowDeadPanel();
            }
            return;
        }

        if (isDead) return;

        HandleMovement();
        HandleJump();
        UpdateAnimation();

        // Kiểm tra nếu rơi xuống vực
        if (transform.position.y < deathHeight)
        {
            Die();
        }
    }

    private void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        if (moveInput > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    private void HandleJump()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            audioManager.PlayJumpSound();
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    private void UpdateAnimation()
    {
        bool isRunning = Mathf.Abs(rb.velocity.x) > 0.1f;
        animator.SetBool("isRunning", isRunning);
    }

    public void Die()
    {
        isDead = true;
        rb.velocity = Vector2.zero;
        Time.timeScale = 0f;
        revivePanel.SetActive(true);
        currentCountdown = reviveCountdown;
        isReviving = true;

    }

    public void ShowDeadPanel()
    {
        isReviving = false;
        revivePanel.SetActive(false);
        deadPanel.SetActive(true);
    }

    public void OnReviveSuccess()
    {
        isDead = false;
        isReviving = false;
        Time.timeScale = 1f;
        revivePanel.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
