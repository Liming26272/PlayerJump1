using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MovementPlayer : MonoBehaviour
{
    // =========================
    // MOVEMENT
    // =========================
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    // =========================
    // GROUND CHECK
    // =========================
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.3f;
    public LayerMask groundLayer;

    // =========================
    // DOUBLE JUMP
    // =========================
    [Header("Double Jump")]
    public int extraJumpsValue = 1;

    private int extraJumps;

    // =========================
    // COMPONENT
    // =========================
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // =========================
    // STATUS
    // =========================
    private bool isGrounded;
    private bool wasGrounded;

    // =========================
    // START
    // =========================
    void Start()
    {
        // Ambil component
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Set jumlah double jump awal
        extraJumps = extraJumpsValue;
    }

    // =========================
    // UPDATE
    // =========================
    void Update()
    {
        // =========================
        // MOVE
        // =========================
        // float moveInput = Input.GetAxis("Horizontal");
        float moveInput = Input.GetAxisRaw("Horizontal");

        // Gerakkan player kanan/kiri
        rb.linearVelocity = new Vector2(
            moveInput * moveSpeed,
            rb.linearVelocity.y
        );

        // =========================
        // FLIP KARAKTER
        // =========================
        if (moveInput > 0)
        {
            // Hadap kanan
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            // Hadap kiri
            spriteRenderer.flipX = true;
        }

        // =========================
        // JUMP + DOUBLE JUMP
        // =========================
        if (Input.GetButtonDown("Jump"))
        {
            // Lompat pertama
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                // Reset double jump
                extraJumps = extraJumpsValue;
            }

            // Double jump
            else if (extraJumps > 0)
            {
                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    jumpForce
                );

                // Kurangi sisa jump
                extraJumps--;
            }
        }

        // =========================
        // ANIMATION
        // =========================
        SetAnimation(moveInput);
    }

    // =========================
    // FIXED UPDATE
    // =========================
    void FixedUpdate()
    {
        // Simpan status grounded sebelumnya
        wasGrounded = isGrounded;

        // Cek player menyentuh tanah atau tidak
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Reset double jump saat mendarat
        if (!wasGrounded && isGrounded)
        {
            extraJumps = extraJumpsValue;
        }
    }

    // =========================
    // ANIMATION
    // =========================
    private void SetAnimation(float moveInput)
    {
        // Saat di tanah
        if (isGrounded)
        {
            // Idle
            if (moveInput == 0)
            {
                animator.Play("Player_Idle1");
            }

            // Run
            else
            {
                animator.Play("Player_Run1");
            }
        }

        // Saat di udara
        // else
        // {
        //     // Naik
        //     if (rb.linearVelocity.y > 0)
        //     {
        //         animator.Play("Player_Jump");
        //     }

        //     // Turun
        //     else
        //     {
        //         animator.Play("Player_Fall");
        //     }
        // }
    }

    // =========================
    // GIZMOS GROUND CHECK
    // =========================
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }
    }
}