using System.Collections.Generic;
// using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Player_Health : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private int hp, maxHP = 3;

    [Header("HP sprites")]
    [SerializeField] GameObject heartParent;
    [SerializeField] Sprite fullHeart;
    [SerializeField] Sprite emptyHeart;
    [SerializeField] Sprite extraHeart;
    
    [Header("UI manager")]
    [SerializeField] private Pause_Manager manager;

    private List<UnityEngine.UI.Image> hearts;
    void Start()
    {
        hp = maxHP;
        hearts = new List<UnityEngine.UI.Image>();
        for(int i = 0; i < maxHP; i++)
        {
            hearts.Add(heartParent.transform.GetChild(i).GetComponent<UnityEngine.UI.Image>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        DeathTrigger();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collider = collision.gameObject;
        if(collider.tag == "Enemy")
        {
            HpChange(collider.GetComponent<Enemy_Patrol>().GetDamage());
        }
    }

    public void HpChange(int points)
    {
        if(points > 0 && hp > maxHP)
        {
            points = 0;
        }
        hp+=points;
        UpdateHearts();
    }

    private void UpdateHearts()
    {
        for(int i = 0; i < maxHP; i++)
        {
            hearts[i].sprite = (i < hp) ? fullHeart : emptyHeart;
        }
    }

    private void DeathTrigger()
    {
        if(hp <= 0)
        {
            gameObject.SetActive(false);
            manager.DeathTrigger();
        }
    }
}
