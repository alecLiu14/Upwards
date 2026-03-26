using UnityEngine;

public class Projectile : MonoBehaviour
{
    // [SerializeField] private SpriteRenderer playerSprite;
    private Rigidbody2D rb;
    private float direction = 0f;
    private float speed = 50.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = new Vector2(direction * speed, 0f);
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void SetDirection(float value)
    {
        direction = value; 
        if (value < 0)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Enemy_Health enemyHealth = collision.gameObject.GetComponent<Enemy_Health>();
            enemyHealth.HpChange(-1);
        }
        if(collision.gameObject.tag != "Player")
        {
            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
