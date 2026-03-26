using System.Collections;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Movement : MonoBehaviour
{
    [SerializeField] private Pause_Manager manager;

    [Header("Movement")]
    [SerializeField] private float speed;
    [SerializeField] private float jump = 500;
    
    [Header("Ground Check")]
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.15f;
    [SerializeField] LayerMask groundLayer;

    
    [Header("Jump Feel")]
    [SerializeField] float fallMultiplier = 2.5f;   // faster fall
    [SerializeField] float lowJumpMultiplier = 2f;

    [Header("Dashing Mechanic")]
    private bool canDash = true, isDashing;
    [SerializeField] private float dashingPower = 35f, dashingTime = 0.2f, dashingCooldown = 1f;
    private Rigidbody2D rb;
    private Vector2 moveDir;
    private SpriteRenderer sprite;
    private bool isGrounded = true;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isDashing)
        {
            return;
        }
        
        if(Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }

        moveDir = InputSystem.actions["Move"].ReadValue<Vector2>();
        
        if (moveDir.x < 0)
        {
            sprite.flipX = true;
        }
        else if (moveDir.x > 0)
        {
            sprite.flipX = false;
        }

        if(Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }
    }

    void FixedUpdate()
    {
        if(isDashing)
        {
            return;
        } // dashing = co-routine to do dash but block update and fixedUpdate from running for dashing time
        rb.linearVelocity = new Vector2(moveDir.x * speed, rb.linearVelocity.y);
        JumpPhysics();
        CheckGrounded();
    }

    public void Teleport(Vector3 coords)
    {
        transform.position = coords;
    }

    private void Jump()
    {
        print("hi");
        rb.AddForceY(jump, ForceMode2D.Impulse);        
    }

    private void JumpPhysics()
    {
        if (rb.linearVelocity.y < 0)
        {
            // Falling — apply extra gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            // Released jump early — cut height
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float ogGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(transform.localScale.x * dashingPower, 0f);
        yield return new WaitForSeconds(dashingTime);
        rb.gravityScale = ogGravity;
        isDashing = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }

    
    void OnTriggerEnter2D(Collider2D collision)
    {
        //GameObject childWall = collision., player = collision.gameObject;
        if(collision.tag == "Exit")
        {
            manager.WinTrigger();
        }
    }
}
