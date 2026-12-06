using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class CollisionLogic : MonoBehaviour
{
    [SerializeField] private Vector3 bottomLeftBound, bottomRightBound;
    [SerializeField] int rayCastCount = 2;
    [SerializeField] float rayDist; 
    [SerializeField] LayerMask layerMask;
    [SerializeField] bool grounded;
    [SerializeField] float echelon = 0.01f;
    

    BoxCollider2D col;
    PlayerController playerController;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        playerController = GetComponent<PlayerController>();
    }

    public void BoundsCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        VerticalCheck(ref displacement, ref vel);
    }

    //Checks bounds above and below
    private void VerticalCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        bottomLeftBound = col.bounds.min;
        bottomRightBound = bottomLeftBound + col.bounds.extents.x * 2 * Vector3.right;

        float yDirection = Vector3.Normalize(displacement).y; 
        float distance = bottomRightBound.x - bottomLeftBound.x;
        float partitionDist = distance / (rayCastCount - 1);

        Vector2 rayOrigin = bottomLeftBound;

        for (int i = 0; i < rayCastCount; i++)
        {

            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, yDirection * Vector2.up, displacement.y);
            Debug.DrawRay(rayOrigin, yDirection * Vector2.up, Color.red);

            //If ray collides with ground layer, set displacement equal to distance of ray collision. 
            if (hit)
            {
                grounded = true;
                displacement.y = hit.distance >= echelon ? hit.distance : 0;
                Debug.Log("Y displacement :  " + displacement.y);
                vel.y = 0.1f; 
            }

            rayOrigin += partitionDist * Vector2.right;
        }

    }
}
