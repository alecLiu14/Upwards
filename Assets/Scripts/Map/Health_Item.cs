using UnityEngine;

public class Health_Item : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        //GameObject childWall = collision., player = collision.gameObject;
        if(collision.tag == "Player")
        {
            collision.gameObject.GetComponent<Player_Health>().HpChange(2);
            Destroy(gameObject);
        }
    }
}
