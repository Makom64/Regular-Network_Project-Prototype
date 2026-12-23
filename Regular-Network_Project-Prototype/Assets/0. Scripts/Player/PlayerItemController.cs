using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerItemController : MonoBehaviour
{
    [SerializeField] private InputActionReference _swapInput;
    [SerializeField] private InputActionReference _useFirstItemInput;
    [SerializeField] private InputActionReference _useSecondItemInput;
    [SerializeField] private QuickSlotUIController _quitckSlotUI;

    private ItemData _tempItem;
    
    private List<ItemData> Items = new();
    public Action<List<ItemData>> _onItemChanged;
    
    // 이벤트 함수 ---------------------------------------------------------------------
    
    private void OnEnable()
    {
        EnableInputActions();
        BindInputActions();
        _onItemChanged += _quitckSlotUI.RefreshItemSlots;
        _onItemChanged.Invoke(Items);
    }

    private void OnDisable()
    {
        UnbindInputActions();
        DisableInputActions();
        _onItemChanged -= _quitckSlotUI.RefreshItemSlots;
    }
    
    // InputSystem 활성화, 구독/해제 -----------------------------------------------

    private void EnableInputActions()
    {
        _swapInput.action.Enable();
        _useFirstItemInput.action.Enable();
        _useSecondItemInput.action.Enable();
    }

    private void DisableInputActions()
    {
        _swapInput.action.Disable();
        _useFirstItemInput.action.Disable();
        _useSecondItemInput.action.Disable();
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
    
    // 메서드들 --------------------------------------------------------------------

    private void OnSwap(InputAction.CallbackContext ctx)
    {
        SwapItem();
    }

    private void SwapItem()
    {
        // 아이템을 안 가지고 있으면
        if (Items.Count == 0)
        {
            Debug.Log($"ItemController : 아이템을 가지고 있지 않습니다.");
            return;
        }

        // 아이템이 하나 뿐이면
        if (Items.Count == 1)
        {
            Debug.Log($"ItemController : 아이템이 하나 밖에 없습니다.");
            return;
        }

        // 아이템을 2개 가지고 있는 경우에
        _tempItem = Items[0];
        Items[0] = Items[1];
        Items[1] = _tempItem;
        _onItemChanged?.Invoke(Items);
    }

    public void AddItem(ItemData item)
    {
        Items.Add(item);
        _onItemChanged?.Invoke(Items);
    }

    private void OnUseFirstItem(InputAction.CallbackContext ctx)
    {
        if (Items.Count == 0)
        {
            Debug.Log($"ItemController : 사용할 1번 아이템이 없습니다!");
            return;
        }
        Debug.Log($"ItemController : {Items[0].Description}");
    }

    private void OnUseSecondItem(InputAction.CallbackContext ctx)
    {
        if (Items.Count != 2)
        {
            Debug.Log($"ItemController : 사용할 2번 아이템이 없습니다!");
            return;
        }
        Debug.Log($"ItemController : {Items[1].Description}");
    }
}
