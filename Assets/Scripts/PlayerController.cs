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
    Vector2 moveInput;
    [SerializeField] double jumpPressedTime;
    [SerializeField] bool jumpButtonPressed, jumpButtonCancelled;
    CollisionLogic collisionLogic;

    private void Awake()
    {
        collisionLogic = GetComponent<CollisionLogic>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    //OnMove doesn't apply per update just when a new input is detected. 
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (collisionLogic.grounded)
        { 
            velocity.y = jumpVel;
        }

        jumpButtonPressed = context.ReadValueAsButton();
        jumpButtonCancelled = context.canceled; 
    }

    private void FixedUpdate()
    {
        displacement.y = (velocity.y * Time.deltaTime + 0.5f * gravity * Time.deltaTime * Time.deltaTime);

        jumpPressedTime = jumpButtonPressed ? jumpPressedTime + Time.deltaTime: 0;

        if (moveInput.x != 0)
        {
            displacement.x = moveInput.x * Time.deltaTime * velocity.x + 0.5f * playerData.runAccel * Time.deltaTime * Time.deltaTime;
            
            if (velocity.x > playerData.maxRunSpeed)
            {
                velocity.x = playerData.maxRunSpeed;
            }

            else
            {
                velocity.x += playerData.runAccel * Time.deltaTime;
            }

        }
        else
        {
            displacement.x = 0;
            velocity.x = 0;
        }

        //If we are not grounded apply gravity
        if (!collisionLogic.grounded)
        {
            //If we are not grounded and the jump button is cancelled

            if (jumpButtonCancelled && jumpPressedTime < playerData.jumpTime)
            {
                velocity.y += playerData.gravityMul * gravity * Time.deltaTime;
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
            }

        }

        collisionLogic.BoundsCheck(ref displacement, ref velocity);

        transform.Translate(displacement);
    }
}
