using Unity.VisualScripting;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    [Header("Enemy specs")]
    [SerializeField] private int maxHP = 5;
    [SerializeField] private int damage = 1;

    [Header("Portal Loading")]
    [SerializeField] private bool portalLoader = false;
    [SerializeField] private GameObject portal;
    private int hp;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        DeathTrigger();
    }

    public void HpChange(int points)
    {
        hp+=points;
    }

    private void DeathTrigger()
    {
        if(hp <= 0)
        {
            //death sequence -> set gameObject inactive
            gameObject.SetActive(false);
            if(portalLoader)
            {
                portal.SetActive(true);
            }
            Destroy(gameObject);
        }
    }
}
