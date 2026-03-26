using UnityEngine;

public class Player_Shooting : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] private float fireRate = 0.3f;
    [SerializeField] private GameObject projPrefab;
    [SerializeField] private SpriteRenderer sprite;

    private float nextFireTime = 0f;
    private Transform self;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // sprite = GetComponent<SpriteRenderer>();
        Cursor.visible = false;
        self = GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Shoot()
    {
        float direction = sprite.flipX ? -1f: 1f;

        GameObject projectile = Instantiate(projPrefab, self.position, Quaternion.identity);
        projectile.GetComponent<Projectile>().SetDirection(direction);
    }
}
