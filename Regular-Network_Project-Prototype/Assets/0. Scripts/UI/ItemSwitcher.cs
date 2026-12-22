using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSwitcher : MonoBehaviour
{
    [SerializeField] private Image _itemSlot1;
    [SerializeField] private Image _itemSlot2;

    public void RefreshItemSlots(List<ItemData> items)
    {
        _itemSlot1.sprite = items[0].Icon;
        _itemSlot2.sprite = items[1].Icon;
    }
}
