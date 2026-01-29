using System.Collections;
using UnityEngine;
using UnityEngine.Animations;

public class TestScript1 : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7.5f;
    public float jumpTime = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private bool isGrounded;
    private bool isJumping;
    private bool isFalling;
    private float jumpTimeCounter;
    private int currentJumpCount = 0;
    public int maxJumpCount = 1;

    private bool isFacingRight = true;

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float moveInput = 0f;
        float deadzone = 0.5f;
        if (Input.GetKey(KeyCode.A)) moveInput = -1f;
        else if (Input.GetKey(KeyCode.D)) moveInput = 1f;
        else
        {
            float axisInput = Input.GetAxis("Horizontal");
            moveInput = Mathf.Abs(axisInput) < deadzone ? 0f : axisInput;
        }

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (moveInput > 0 && !isFacingRight) Flip();
        else if (moveInput < 0 && isFacingRight) Flip();

        isGrounded = Physics2D.BoxCast(boxCollider.bounds.center, boxCollider.bounds.size * new Vector2(0.9f, 1f), 0f, Vector2.down, 0.2f, groundLayer);

        if (isGrounded)
        {
            currentJumpCount = 0;
            isJumping = false;
            isFalling = false;
            animator.SetBool("isJumping", false);
            animator.SetBool("isFalling", false);
        }

        if (Input.GetKeyDown(KeyCode.Space) && currentJumpCount < maxJumpCount)
        {
            Jump();
            isJumping = true;
            animator.SetBool("isJumping", true);
            animator.SetBool("isFalling", false);
        }

        if (Input.GetKey(KeyCode.Space) && isJumping)
        {
            if (jumpTimeCounter > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpTimeCounter -= Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.Space) && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            isJumping = false;
        }

        if (!isGrounded && rb.linearVelocity.y < 0)
        {
            isFalling = true;
            isJumping = false;
            animator.SetBool("isFalling", true);
            animator.SetBool("isJumping", false);
        }
    }


    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        isJumping = true;
        jumpTimeCounter = jumpTime;

        currentJumpCount++;
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }
}