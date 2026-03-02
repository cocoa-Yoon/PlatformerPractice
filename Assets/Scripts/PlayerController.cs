using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Hit Settings")]
    public float knockbackForce = 5f;
    public float invincibleTime = 1f;

    [Header("Fall Settings")]
    public float fallLimitY = -10f;
    public Transform respawnPoint;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;

    private float moveInput;
    private bool isGrounded;
    private bool isInvincible;
    private bool isRespawning;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isRespawning) return;

        // 낙사 체크
        if (transform.position.y < fallLimitY)
        {
            StartCoroutine(Respawn());
            return;
        }

        if (isInvincible)
        {
            moveInput = 0;
            return;
        }

        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }

        UpdateAnimation();
        Flip();
    }

    void FixedUpdate()
    {
        CheckGround();

        if (!isInvincible && !isRespawning)
            Move();
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void UpdateAnimation()
    {
        if (anim == null) return;

        if (anim.GetCurrentAnimatorStateInfo(0).IsName("Hit"))
        {
            return;
        }

        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("isGrounded", isGrounded);
    }

    void Flip()
    {
        if (moveInput == 0) return;

        transform.localScale = new Vector3(
            Mathf.Sign(moveInput),
            1,
            1
        );
    }

    // ===============================
    // 💥 피격 처리
    // ===============================
    public void TakeHit(Vector2 hitDirection)
    {
        if (isInvincible || isRespawning) return;

        UIManager.Instance.TakeDamage(0.5f);

        anim.SetTrigger("Hit");

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(hitDirection * knockbackForce, ForceMode2D.Impulse);

        StartCoroutine(InvincibleRoutine());
    }

    IEnumerator InvincibleRoutine()
    {
        isInvincible = true;

        float timer = 0f;

        while (timer < invincibleTime)
        {
            sr.enabled = !sr.enabled;
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }

        sr.enabled = true;
        isInvincible = false;
    }

    // ===============================
    // 💀 낙사 리스폰
    // ===============================
    IEnumerator Respawn()
    {
        isRespawning = true;

        UIManager.Instance.TakeDamage(1f);

        yield return StartCoroutine(UIManager.Instance.FadeScreen());

        rb.linearVelocity = Vector2.zero;
        transform.position = respawnPoint.position;

        isRespawning = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}