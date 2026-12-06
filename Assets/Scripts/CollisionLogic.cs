using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;


public class CollisionLogic : MonoBehaviour
{
    BoxCollider2D col;
    [SerializeField] List<Bounds> bounds;

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        col.GetShapeBounds(bounds, false, true);
    }
}
