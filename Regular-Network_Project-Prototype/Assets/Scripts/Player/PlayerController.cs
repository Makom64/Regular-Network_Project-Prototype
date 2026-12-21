using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private float _moveSpeed;
    
    [SerializeField] private InputActionReference _switchAction;
    // [SerializeField] private ItemSwitcher _itemSwitcher;

    private Rigidbody _rigidbody;
    private Vector3 _moveDirection;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        _moveInput.action.Enable();
        _switchAction.action.Enable();
        BindInputActions();
    }

    private void FixedUpdate()
    {
        MovePlayer();
        Quaternion rotation = Quaternion.LookRotation(_rigidbody.linearVelocity);
        if (!_moveDirection.Equals(Vector3.zero))
            transform.rotation = rotation;
    }

    private void OnDisable()
    {
        UnbindInputActions();
        _moveInput.action.Disable();
        _switchAction.action.Disable();
    }

    private void BindInputActions()
    {
        _moveInput.action.performed += OnMove;
        _moveInput.action.canceled += OnStopMove;
        //_switchAction.action.performed += _itemSwitcher.SwitchItem;
    }

    private void UnbindInputActions()
    {
        _moveInput.action.performed -= OnMove;
        _moveInput.action.canceled -= OnStopMove;
        //_switchAction.action.performed -= _itemSwitcher.SwitchItem;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        _moveDirection = new Vector3(ctx.ReadValue<Vector2>().x,
            0.0f,
            ctx.ReadValue<Vector2>().y);
    }

    private void OnStopMove(InputAction.CallbackContext ctx)
    {
        _moveDirection = Vector3.zero;
    }

    private void MovePlayer()
    {
        _rigidbody.linearVelocity = _moveDirection * _moveSpeed;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
