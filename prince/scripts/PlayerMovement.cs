using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontalInput;
    [SerializeField] public float moveSpeed = 200f;
    [SerializeField] public float armedMoveSpeed = 150f;
    [SerializeField] public float jumpForce = 10f;
    Vector2 move;
    private Rigidbody2D _rb;
    [SerializeField] private Transform feetPos;
    [SerializeField] private LayerMask groundLayer;
    private Animator animator;
    private bool onGround;
    private SpriteRenderer spriteRenderer;
    private bool hasSword = false;
    private bool isArmed = false;
    private bool isAttacking = false;
    private bool isPickingUpSword = false;
    private int facingDirection = 1;
    private float pickupAnimationTimer = 0f;
    private float attackAnimationTimer = 0f;
    [SerializeField] private float attackAnimationDuration = 0.6f;
    private Door doorInRange = null;
    private bool isEnteringDoor = false;
    private Transform doorEntryPoint;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        // Não permite movimento durante pickup ou ataque
        if (isPickingUpSword || isAttacking)
        {
            _rb.velocity = new Vector2(0, _rb.velocity.y);
            return;
        }

        // Sempre aplica movimento baseado no input
        float currentMoveSpeed = isArmed ? armedMoveSpeed : moveSpeed;
        float newVelocityX = horizontalInput * currentMoveSpeed;
        _rb.velocity = new Vector2(newVelocityX, _rb.velocity.y);
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        onGround = Physics2D.OverlapCircle(feetPos.position, 0.2f, groundLayer);

        if (isEnteringDoor)
        {
            transform.position = new Vector3(
                doorEntryPoint.position.x,
                doorEntryPoint.position.y,
                transform.position.z
            );
            _rb.velocity = Vector2.zero;
            return;
        }
        // Atualiza timer de pickup
        if (isPickingUpSword)
        {
            pickupAnimationTimer -= Time.deltaTime;
            if (pickupAnimationTimer <= 0)
            {
                EndPickupAnimation();
            }
        }

        // Atualiza timer de ataque
        if (isAttacking)
        {
            attackAnimationTimer -= Time.deltaTime;
            if (attackAnimationTimer <= 0)
            {
                EndAttack();
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && onGround && !isArmed && !isPickingUpSword)
        {
            _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }

        // Empunhar/Guardar espada
        if (Input.GetKeyDown(KeyCode.E) && hasSword)
        {
            if (isArmed)
            {
                animator.SetTrigger("guardando");
                isArmed = false;
            }
            else
            {
                animator.SetTrigger("armando");
                isArmed = true;
            }
        }

        // Ataque (só se em terra, não movendo e não atacando)
        if (Input.GetMouseButtonDown(0) && isArmed && !isAttacking && onGround && horizontalInput == 0)
        {
            animator.SetTrigger("ataque");
            isAttacking = true;
            attackAnimationTimer = attackAnimationDuration;
        }

        // Animações no modo armado
        if (isArmed && !isAttacking)
        {
            animator.SetBool("armado", true);

            // Movimento mantendo a orientação visual (facing direction)
            if (horizontalInput > 0)
            {
                facingDirection = 1;
                spriteRenderer.flipX = false;
                animator.SetBool("andarArmado", true);
                animator.SetBool("andarArmadoTras", false);
            }
            else if (horizontalInput < 0)
            {
                facingDirection = -1;
                spriteRenderer.flipX = true;
                animator.SetBool("andarArmado", false);
                animator.SetBool("andarArmadoTras", true);
            }
            else
            {
                animator.SetBool("andarArmado", false);
                animator.SetBool("andarArmadoTras", false);
            }
        }
        else if (isArmed && isAttacking)
        {
            // Durante ataque, mantém a orientação visual
            animator.SetBool("armado", true);
            animator.SetBool("andarArmado", false);
            animator.SetBool("andarArmadoTras", false);

            // Mantém flipX de acordo com facingDirection
            spriteRenderer.flipX = (facingDirection == -1);
        }
        else
        {
            animator.SetBool("armado", false);
            animator.SetBool("andarArmado", false);
            animator.SetBool("andarArmadoTras", false);
            animator.SetBool("moving", Mathf.Abs(_rb.velocity.x) > 0.1f);

            // Movimento normal
            if (horizontalInput > 0)
            {
                spriteRenderer.flipX = false;
                facingDirection = 1;
            }
            else if (horizontalInput < 0)
            {
                spriteRenderer.flipX = true;
                facingDirection = -1;
            }
        }

        // Interação com porta
        if (Input.GetKeyDown(KeyCode.W) && doorInRange != null)
        {
            StartEnterDoor(doorInRange);
        }
    }

    public void PickupSword()
    {
        hasSword = true;
    }

    // Chamado pela espada quando inicia o pickup
    public void StartPickupAnimation(float duration = 1f)
    {
        isPickingUpSword = true;
        pickupAnimationTimer = duration;
    }

    // Chamado internamente quando o timer termina
    public void EndPickupAnimation()
    {
        if (isPickingUpSword)
        {
            isPickingUpSword = false;
            pickupAnimationTimer = 0f;
        }
    }

    // Chamado internamente quando o timer de ataque termina
    public void EndAttack()
    {
        if (isAttacking)
        {
            isAttacking = false;
            attackAnimationTimer = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Door"))
        {
            Door door = collision.GetComponent<Door>();
            if (door != null && door.open)
                doorInRange = door;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Door"))
        {
            doorInRange = null;
        }
    }
    public void StartEnterDoor(Door door)
    {
        isEnteringDoor = true;
        doorEntryPoint = door.entryPoint;
        transform.position = doorEntryPoint.position;
        _rb.velocity = Vector2.zero;
        spriteRenderer.flipX = true;

        animator.SetBool("moving", false);
        animator.SetBool("andarArmado", false);
        animator.SetBool("andarArmadoTras", false);
        animator.SetBool("armado", false);

        animator.SetTrigger("enterDoor");

        StartCoroutine(ScreenFader.Instance.FadeIn(2f));
    }
    public void FinishEnterDoor()
    {
        //trocar de cena
        isEnteringDoor = false;
    }
}