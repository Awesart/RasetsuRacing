using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Properties;
using UnityEditor;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class CollisionLogic : MonoBehaviour
{
    [SerializeField] private RayOriginBounds rayOriginBounds;
    [SerializeField] int rayCastCount = 2;
    [SerializeField] LayerMask layerMask;
    [SerializeField] float skinWidth = 0.015f;
    public bool grounded = false, ceilingHit = false, wallHit = false;
    [SerializeField] float echelon = 0.01f;

    BoxCollider2D col;
    PlayerController playerController;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        
    }

    public void BoundsCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        InitializeRayOrigins();

        VerticalCheck(ref displacement, ref vel);
        HorizontalCheck(ref displacement, ref vel);       
    }

    //Checks bounds right and left
    private void HorizontalCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        //Figure out the location of rayOrigin based on the X direction
        float xDirection = Vector3.Normalize(displacement).x;
        Vector3 bottomBound = xDirection >= 0 ? rayOriginBounds.bottomRightBound : rayOriginBounds.bottomLeftBound;
        Vector3 topBound = xDirection >= 0 ? rayOriginBounds.topRightBound : rayOriginBounds.topLeftBound;
        wallHit = false;

        float distance = topBound.y - bottomBound.y;
        float rayDist = Mathf.Abs(displacement.x) + skinWidth;
        float partitionDist = distance / (rayCastCount - 1);

        Vector3 rayOrigin = bottomBound;

        for (int i = 0; i < rayCastCount; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, xDirection * Vector2.right, rayDist);

            //Lines don't necessarily match up because they are drawn after the player is displaced. 
            Vector3 rayEnd = rayOrigin + displacement.x * Vector3.right;
            Debug.DrawLine(rayOrigin, rayEnd, Color.red);

            //If ray collides with wall layer, set displacement equal to distance of ray collision. 
            if (hit)
            {
                if(xDirection >= 0)
                {
                    displacement.x = xDirection * hit.distance - skinWidth;
                }

                else
                {
                    displacement.x = xDirection * hit.distance + skinWidth;
                }

                vel.x = 0.0f;
                wallHit = true;   
            }

            rayOrigin += partitionDist * Vector3.up;
        }
    }

    //Checks bounds above and below
    private void VerticalCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        //Figure out the location of rayOrigin based on the Y direction
        float yDirection = Vector3.Normalize(displacement).y;
        Vector3 leftBound = yDirection >= 0 ? rayOriginBounds.topLeftBound: rayOriginBounds.bottomLeftBound;
        Vector3 rightBound = yDirection >= 0 ? rayOriginBounds.topRightBound : rayOriginBounds.bottomRightBound;
        grounded = false;
        ceilingHit = false;
        
        float distance = rightBound.x - leftBound.x;
        float rayDist = Mathf.Abs(displacement.y) + skinWidth;
        float partitionDist = distance / (rayCastCount - 1);

        Vector3 rayOrigin = leftBound;  

        for (int i = 0; i < rayCastCount; i++)
        {
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, yDirection * Vector2.up, rayDist);

            //Lines don't necessarily match up because they are drawn after the player is displaced. 
            Vector3 rayEnd = rayOrigin + displacement.y * Vector3.up;
            Debug.DrawLine(rayOrigin, rayEnd, Color.red);

            //If ray collides with ground layer, set displacement equal to distance of ray collision. 
            if (hit)
            {
                if (yDirection <= 0)
                {
                    grounded = true;
                    displacement.y = yDirection * hit.distance + skinWidth;
                }
                else
                {
                    vel.y = 0.0f;
                    ceilingHit = true;
                    displacement.y = yDirection * hit.distance - skinWidth;
                }

            }

            rayOrigin += partitionDist * Vector3.right;
        }
    }

    //Shrink collider bounds and establish the origins for each Ray.
    private void InitializeRayOrigins()
    {
        Bounds shrinkedBounds = new(col.bounds.center, col.bounds.size);

        shrinkedBounds.Expand(skinWidth * -2);

        rayOriginBounds.bottomLeftBound = shrinkedBounds.min;
        rayOriginBounds.bottomRightBound = new Vector3(shrinkedBounds.max.x, shrinkedBounds.min.y);
        rayOriginBounds.topLeftBound = new Vector3(shrinkedBounds.min.x, shrinkedBounds.max.y);
        rayOriginBounds.topRightBound = shrinkedBounds.max;

    }

    private struct RayOriginBounds
    {
        public Vector3 bottomLeftBound;
        public Vector3 bottomRightBound;
        public Vector3 topLeftBound;
        public Vector3 topRightBound;
    }

}
