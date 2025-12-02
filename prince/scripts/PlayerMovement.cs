using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontalInput;
    [SerializeField] public float moveSpeed = 200f;
    [SerializeField] public float jumpForce = 10f;
    Vector2 move;
    private Rigidbody2D _rb;
    [SerializeField] private Transform feetPos;
    [SerializeField] private LayerMask groundLayer;
    private Animator animator;
    private bool onGround;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void FixedUpdate()
    {
        _rb.velocity = new Vector2(horizontalInput * moveSpeed, _rb.velocity.y);
    }
    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
        onGround = Physics2D.OverlapCircle(feetPos.position, 0.2f, groundLayer);

        animator.SetBool("moving", Mathf.Abs(_rb.velocity.x) > 0.1f);
        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
        }
    }
}