using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private InputActionReference _mouseDeltaInput;
    [SerializeField] private float _mouseSensitivity;
    [SerializeField] private float _minPitch;
    [SerializeField] private float _maxPitch;

    private Rigidbody _rigidbody;
    private Vector3 _moveDirection;
    private float _horizontalRotate;
    private float _verticalRotate;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        EnableInputActions();
        BindInputActions();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void Update()
    {
        CameraRotate();
    }

    private void OnDisable()
    {
        UnbindInputActions();
        DisableInputActions();
    }

    private void EnableInputActions()
    {
        _moveInput.action.Enable();
        _mouseDeltaInput.action.Enable();
    }

    private void DisableInputActions()
    {
        _moveInput.action.Disable();
        _mouseDeltaInput.action.Disable();
    }

    private void BindInputActions()
    {
        _moveInput.action.performed += OnMove;
        _moveInput.action.canceled += OnStopMove;
        _mouseDeltaInput.action.performed += OnRotateCamera;
    }

    private void UnbindInputActions()
    {
        _moveInput.action.performed -= OnMove;
        _moveInput.action.canceled -= OnStopMove;
        _mouseDeltaInput.action.performed -= OnRotateCamera;
    }
    
    // 플레이어 이동 --------------------------------------------------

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
    
    // 플레이어 시점 마우스 회전 ---------------------------------------------------

    private void OnRotateCamera(InputAction.CallbackContext ctx)
    {
        _horizontalRotate += ctx.ReadValue<Vector2>().x * _mouseSensitivity * Time.deltaTime;
        _verticalRotate += ctx.ReadValue<Vector2>().y * _mouseSensitivity * Time.deltaTime;
    }

    private void CameraRotate()
    {
        _verticalRotate = Mathf.Clamp(_verticalRotate, -_maxPitch, _maxPitch);
        
        Quaternion rotation = Quaternion.Euler(_verticalRotate, _horizontalRotate, 0.0f);
        transform.rotation = rotation;
        
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
