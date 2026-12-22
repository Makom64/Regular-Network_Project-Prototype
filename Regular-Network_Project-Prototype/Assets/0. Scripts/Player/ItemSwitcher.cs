using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemSwitcher : MonoBehaviour
{
    [SerializeField] private Image _itemSlot1;
    [SerializeField] private Image _itemSlot2;

    private Sprite _itemSprite;

    public void SwitchItem(InputAction.CallbackContext ctx)
    {
        _itemSprite = _itemSlot1.sprite;
        _itemSlot1.sprite = _itemSlot2.sprite;
        _itemSlot2.sprite = _itemSprite;
    }
}
