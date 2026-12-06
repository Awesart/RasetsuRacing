using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    [SerializeField] PlayerData playerData;
    private float gravity;

    Vector2 position; 
    Vector2 velocity; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gravity = (-2 * playerData.jumpHeight * (playerData.horizontalVelocity * playerData.horizontalVelocity)) / (playerData.horizontalDistance * playerData.horizontalDistance);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private void FixedUpdate()
    {
        velocity.y += gravity * Time.deltaTime;

        transform.Translate(Vector2.up * velocity * Time.deltaTime);
    }
}
