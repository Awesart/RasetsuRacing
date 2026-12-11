using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(CollisionLogic))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerData playerData;
    private float gravity => (-2 * playerData.jumpHeight) / (playerData.jumpTime * playerData.jumpTime);
    private float jumpVel => (2 * playerData.jumpHeight / playerData.jumpTime);

    [SerializeField] Vector2 displacement; 
    [SerializeField] Vector2 velocity;
    [SerializeField] double jumpPressedTime;
    CollisionLogic collisionLogic;

    private void Awake()
    {
        collisionLogic = GetComponent<CollisionLogic>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (collisionLogic.grounded)
        { 
            velocity.y = jumpVel;
            jumpPressedTime = context.duration;
        }
    }

    private void FixedUpdate()
    {
        displacement.y = (velocity.y * Time.deltaTime + 0.5f * gravity * Time.deltaTime * Time.deltaTime);

        if (!collisionLogic.grounded)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        collisionLogic.BoundsCheck(ref displacement, ref velocity);

        transform.Translate(displacement);
    }
}
