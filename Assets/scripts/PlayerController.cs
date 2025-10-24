using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 7f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask whatIsGround;

    private Rigidbody2D rb;
    private Animator anim;
    private bool grounded;

    void Awake()
    {
        // force-get components no matter what
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3;
            rb.freezeRotation = true;
        }

        anim = GetComponent<Animator>();
        if (anim == null)
        {
            Debug.LogWarning("⚠️ No Animator found on " + gameObject.name);
        }
    }

    void Update()
    {
        // ----- MOVEMENT -----
        float moveInput = Input.GetAxisRaw("Horizontal"); // supports A/D & arrows
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);

        // Flip sprite based on direction
        if (moveInput < 0)
            GetComponent<SpriteRenderer>().flipX = true;
        else if (moveInput > 0)
            GetComponent<SpriteRenderer>().flipX = false;

        // ----- JUMP -----
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpHeight);
        }

        // ----- ANIMATION -----
        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(rb.velocity.x));
            anim.SetFloat("height", rb.velocity.y);
            anim.SetBool("grounded", grounded);
        }
    }

    void FixedUpdate()
    {
        grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, whatIsGround);
    }
}