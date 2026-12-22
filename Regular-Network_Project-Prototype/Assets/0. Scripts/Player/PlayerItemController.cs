using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemController : MonoBehaviour
{
    public List<ItemData> _items = new();
    public InputActionReference _swapInput;
    public ItemSwitcher _switcher;
    public InputActionReference _useFirstItemInput;
    public InputActionReference _useSecondItemInput;

    private ItemData _tempItem;
    public Action<List<ItemData>> _onItemChanged;
    public GameObject GameObject
    {
        get => gameObject;
        set => GameObject = value;
    }
    
    private void OnEnable()
    {
        _swapInput.action.Enable();
        _useFirstItemInput.action.Enable();
        _useSecondItemInput.action.Enable();
        BindInputActions();
        _onItemChanged += _switcher.RefreshItemSlots;
        _onItemChanged.Invoke(_items);
    }

    private void Update()
    {
        
    }

    private void OnDisable()
    {
        _swapInput.action.Disable();
        _useFirstItemInput.action.Disable();
        _useSecondItemInput.action.Disable();
        UnbindInputActions();
        _onItemChanged -= _switcher.RefreshItemSlots;
    }

    private void BindInputActions()
    {
        _swapInput.action.performed += OnSwap;
        _useFirstItemInput.action.performed += OnUseFirstItem;
        _useSecondItemInput.action.performed += OnUseSecondItem;
    }

    private void UnbindInputActions()
    {
        _swapInput.action.performed -= OnSwap;
        _useFirstItemInput.action.performed -= OnUseFirstItem;
        _useSecondItemInput.action.performed -= OnUseSecondItem;
    }

    private void OnSwap(InputAction.CallbackContext ctx)
    {
        SwapItem();
    }

    public void SwapItem()
    {
        if (_items.Count == 0)
        {
            return;
        }

        if (_items.Count == 1)
        {
            return;
        }
        
        _tempItem = _items[0];
        _items[0] = _items[1];
        _items[1] = _tempItem;
        _onItemChanged.Invoke(_items);
    }

    private void OnUseFirstItem(InputAction.CallbackContext ctx)
    {
        Debug.Log($"ItemController : {_items[0].Description}");
    }

    private void OnUseSecondItem(InputAction.CallbackContext ctx)
    {
        Debug.Log($"ItemController : {_items[1].Description}");
    }
}
