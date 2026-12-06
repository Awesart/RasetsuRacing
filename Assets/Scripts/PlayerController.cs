using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(CollisionLogic))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerData playerData;
    private float gravity => (-2 * playerData.jumpHeight * (playerData.horizontalVelocity * playerData.horizontalVelocity)) / (playerData.horizontalDistance * playerData.horizontalDistance);

    Vector2 displacement; 
    Vector2 velocity;
    CollisionLogic collisionLogic;

    private void Awake()
    {
        collisionLogic = GetComponent<CollisionLogic>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void FixedUpdate()
    {
        displacement.y = (float)(velocity.y * Time.deltaTime + 0.5 * gravity * Time.deltaTime * Time.deltaTime); 
        velocity.y += gravity * Time.deltaTime;

        collisionLogic.BoundsCheck(ref displacement, ref velocity);

        transform.Translate(displacement);
    }
}
