using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    private InputActionReference moveAction;
    
    [SerializeField]
    private InputActionReference jumpAction;
 
    private InputAction _move;
    private InputAction _jump;
    private bool _jumpQueued;
 
    public Vector2 Movement => _move.ReadValue<Vector2>();
 
    public bool JumpPerformed()
    {
        var jumpPerformed = _jumpQueued;
        _jumpQueued = false;
        return jumpPerformed;
    }
 
    private void Awake()
    {
        _move = moveAction.action;
        _jump = jumpAction.action;
    }
 
    private void OnEnable()
    {
        _move.Enable();
        _jump.Enable();
        _jump.performed += OnJumpPerformed;
    }
 
    private void OnDisable()
    {
        _jump.performed -= OnJumpPerformed;
        _move.Disable();
        _jump.Disable();
    }
 
    private void OnJumpPerformed(InputAction.CallbackContext ctx) => _jumpQueued = true;
}
