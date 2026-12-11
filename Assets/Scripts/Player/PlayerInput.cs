using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    InputSystem_Actions playerInputActions;
    public Vector2 MovementInput { get; private set; }

    void Awake()
    {
        playerInputActions = new InputSystem_Actions();
    }

    void OnEnable()
    {
        playerInputActions.Enable();
        playerInputActions.Player.Move.performed += OnMovement;
        playerInputActions.Player.Move.canceled += OnMovement;
    }

    void OnDisable()
    {
        playerInputActions.Player.Move.performed -= OnMovement;
        playerInputActions.Player.Move.canceled -= OnMovement;
        playerInputActions.Disable();
    }

    private void OnMovement(InputAction.CallbackContext context)
    {
        MovementInput = context.ReadValue<Vector2>();
    }
}
