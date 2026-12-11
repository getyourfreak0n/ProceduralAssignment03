using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed;
        
        NewInputActions inputActions;
        Rigidbody _rb;
        Vector2 _moveInput;
        Vector3 _moveDir;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            inputActions = new NewInputActions();
        }

        void OnEnable()
        {
            inputActions.Enable();

            inputActions.Player.Move.performed += OnMovePerformed;
            inputActions.Player.Move.canceled += OnMoveCanceled;
        }
        
        void OnDisable()
        {
            inputActions.Player.Move.performed -= OnMovePerformed;
            inputActions.Player.Move.canceled -= OnMoveCanceled;
            
            inputActions.Disable();
        }

        void FixedUpdate()
        {
            Vector3 targetVelocity = _moveDir * moveSpeed;
            targetVelocity.y = _rb.linearVelocity.y;
            _rb.linearVelocity = targetVelocity;
        }

        void OnMoveCanceled(InputAction.CallbackContext ctx)
        {
            _moveDir = Vector2.zero;
        }

        void OnMovePerformed(InputAction.CallbackContext ctx)
        {
            _moveInput = ctx.ReadValue<Vector2>();
            _moveDir = new Vector3(_moveInput.x, 0, _moveInput.y).normalized;
        }
        
    }
}
