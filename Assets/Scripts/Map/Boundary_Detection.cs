using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Boundary_Detection : MonoBehaviour
{
    [SerializeField] private GameObject parentReturns;
    [SerializeField] private Pause_Manager manager;

    private List<Vector3> returnPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        returnPoints = new List<Vector3>();
        for(int i = 0; i < parentReturns.transform.childCount; i++)
        {   
                            //gets child from parent at index i, accesses game object to get Vector3 component
            returnPoints.Add(parentReturns.transform.GetChild(i).gameObject.GetComponent<Transform>().position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject childWall = collision.otherCollider.gameObject, player = collision.gameObject;
        print(player + " hit " + childWall);
        if(player.tag == "Player")
        {
            if(childWall.tag == "Pit Bounds" )
            {
                // send player back up + deduct one life
                Vector3 returnPoint = returnPoints[int.Parse(childWall.name)];
                player.GetComponent<Player_Movement>().Teleport(returnPoint);
                player.GetComponent<Player_Health>().HpChange(-1);

            }
        }
    }
}
