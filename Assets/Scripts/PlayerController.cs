using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const int JumpVelocity = 10;

    [SerializeField]
    private Rigidbody playerRigidbody;
    
    [SerializeField]
    private PlayerInput playerInput;
    
    private void FixedUpdate()
    {
        if (playerInput.JumpPerformed())
        {
            playerRigidbody.linearVelocity += Vector3.up * JumpVelocity;
        }
        
        var movement = playerInput.Movement;
        playerRigidbody.AddForce(movement.x, 0, movement.y);
    }
}
