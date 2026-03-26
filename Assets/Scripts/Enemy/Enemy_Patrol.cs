using UnityEngine;

public class Enemy_Patrol : MonoBehaviour
{
    [Header("General")]
    [SerializeField] private float speed = 3f;

    [Header("Waypoints")]
    [SerializeField] private Transform rightPoint;
    [SerializeField] private Transform leftPoint;

    [Header("Ground/Wall Detection")]
    [SerializeField] private Transform groundDetect;
    [SerializeField] private float detectRadius = .2f;
    [SerializeField] private LayerMask groundLayer;
    
    private int damage = -1;
    private bool movingRight = true;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        CheckEdges();
    }

    void FixedUpdate()
    {
        float direction = movingRight ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocityY);
        // spriteRenderer.flipX = !movingRight; // when sprite is set up
    }

    void TurnAround()
    {
        movingRight = !movingRight;
    }

    void CheckEdges() // waypoint checking
    {
        if (movingRight && transform.position.x <= rightPoint.position.x)
            TurnAround();
        else if (!movingRight && transform.position.x >= leftPoint.position.x)
            TurnAround();
    }
    
    public int GetDamage()
    {
       return damage; 
    }
}
