using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private PlayerInput playerInput;
    
    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        FixedUpdate();
    }

    private void FixedUpdate()
    {
        Vector2 movementInput = playerInput.MovementInput;
        Vector3 movement = new Vector3(movementInput.x, movementInput.y, 0f) * speed * Time.fixedDeltaTime;
        transform.Translate(movement);
    }
}
