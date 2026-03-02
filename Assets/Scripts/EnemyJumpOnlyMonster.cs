using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyJumpOnlyMonster : MonoBehaviour
{
    [Header("Jump Setting")]
    public float jumpForceY = 7f;
    public float jumpForceX = 3f;

    [Header("Random Jump Range")]
    public float minJumpX = 2f;
    public float maxJumpX = 4f;
    public float minJumpY = 6f;
    public float maxJumpY = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    Rigidbody2D rb;
    Animator anim;

    bool jumpingRight = true;
    bool isJumping = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        StartCoroutine(JumpLoop());
    }

    void Update()
    {
        anim.SetBool("IsGrounded", IsGrounded());
    }

    IEnumerator JumpLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1.5f, 2.5f));

            if (IsGrounded() && !isJumping)
            {
                Jump();
            }
        }
    }

    void Jump()
    {
        isJumping = true;

        float dir = jumpingRight ? 1 : -1;

        float randomX = Random.Range(2f, 4f);
        float randomY = Random.Range(6f, 8f);

        rb.linearVelocity = new Vector2(dir * randomX, randomY);

        anim.SetTrigger("Jump");

        Flip(dir);
        jumpingRight = !jumpingRight;

        StartCoroutine(CheckLanding());
    }

    IEnumerator CheckLanding()
    {
        yield return new WaitUntil(() => IsGrounded());

        isJumping = false;
    }

    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void Flip(float dir)
    {
        transform.localScale = new Vector3(dir > 0 ? 1 : -1, 1, 1);
    }
}