using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private InputSystem_Actions playerInputActions;

    public Vector2 MovementInput { get; private set; }

    private void Awake()
    {
        playerInputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        playerInputActions.Enable();
        playerInputActions.Player.Move.performed += OnMovement;
        playerInputActions.Player.Move.canceled += OnMovement;
        playerInputActions.Player.Attack.performed += OnAttack;
        playerInputActions.Player.Interact.performed += OnInteract;
    }

    private void OnDisable()
    {
        playerInputActions.Player.Move.performed -= OnMovement;
        playerInputActions.Player.Move.canceled -= OnMovement;
        playerInputActions.Player.Attack.performed -= OnAttack;
        playerInputActions.Player.Interact.performed -= OnInteract;
        playerInputActions.Disable();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.digit1Key.wasPressedThisFrame) PlayerEvents.Instance?.RaisePlayerUseItem(0);
        if (keyboard.digit2Key.wasPressedThisFrame) PlayerEvents.Instance?.RaisePlayerUseItem(1);
        if (keyboard.escapeKey.wasPressedThisFrame) PauseGame();
    }

    private void OnMovement(InputAction.CallbackContext context)
    {
        MovementInput = context.ReadValue<Vector2>();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        PlayerEvents.Instance?.RaisePlayerInteract();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        PlayerEvents.Instance?.RaisePlayerAttack();
    }

    private void PauseGame()
    {
        if (GameplayUI.Instance != null)
        {
            if (GameplayUI.Instance.IsPaused)
            {
                GameplayUI.Instance.HidePauseMenu();
            }
            else
            {
                GameplayUI.Instance.ShowPauseMenu();
            }
        }
    }
}