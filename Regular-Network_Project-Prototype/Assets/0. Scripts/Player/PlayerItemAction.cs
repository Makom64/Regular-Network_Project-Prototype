using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemAction : MonoBehaviour
{
    [SerializeField] private InputAction _useItem1Input;
    [SerializeField] private InputAction _useItem2Input;

    private void OnEnable()
    {
        _useItem1Input.Enable();
        _useItem2Input.Enable();
    }

    private void OnDisable()
    {
        _useItem1Input.Disable();
        _useItem2Input.Disable();
    }
    
    private void BindInputActions(InputAction.CallbackContext ctx)
    {
        
    }

    private void UnBindInputActions(InputAction.CallbackContext ctx)
    {
        
    }
}
