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
    public bool grounded = false, wallHit = false;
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
    }

    //Checks bounds above and below
    private void VerticalCheck(ref Vector2 displacement, ref Vector2 vel)
    {
        //Figure out the location of rayOrigin based on the Y direction
        float yDirection = Vector3.Normalize(displacement).y;
        Vector3 leftBound = yDirection >= 0 ? rayOriginBounds.topLeftBound: rayOriginBounds.bottomLeftBound;
        Vector3 rightBound = yDirection >= 0 ? rayOriginBounds.topRightBound : rayOriginBounds.bottomRightBound;
        grounded = false;
        wallHit = false;
        
        float distance = rightBound.x - leftBound.x;
        float rayDist = Mathf.Abs(displacement.y);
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
                    vel.y = -0.01f;
                    grounded = true;
                    displacement.y = hit.distance >= echelon ? hit.distance : 0;
                }
                else
                {
                    vel.y = 0.0f;
                    wallHit = true;
                }

            }

            rayOrigin += partitionDist * Vector3.right;
        }
    }

    //Shrink collider bounds and establish the origins for each Ray.
    private void InitializeRayOrigins()
    {
        float shrinkedAmount = col.bounds.extents.x * -0.15f;
        Bounds shrinkedBounds = new(col.bounds.center, col.bounds.size);

        //shrinkedBounds.Expand(shrinkedAmount);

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
