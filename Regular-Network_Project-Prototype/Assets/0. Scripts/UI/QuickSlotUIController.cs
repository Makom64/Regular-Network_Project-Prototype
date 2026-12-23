using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuickSlotUIController : MonoBehaviour
{
    [SerializeField] private Image _firstSlot;
    [SerializeField] private Image _secondSlot;
    [SerializeField] private Sprite _emptyIcon;

    public void RefreshItemSlots(List<ItemData> items)
    {
        switch (items.Count)
        {
            case 0:
                _firstSlot.sprite = _emptyIcon;
                _secondSlot.sprite = _emptyIcon;
                break;
            case 1:
                _firstSlot.sprite = items[0].Icon;
                break;
            case 2:
                _firstSlot.sprite = items[0].Icon;
                _secondSlot.sprite = items[1].Icon;
                break;
            default:
                break;
        }
    }
}
