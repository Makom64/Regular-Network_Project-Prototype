using UnityEngine;
using UnityEngine.UI;

public class PickUpItem : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private Image _itemIcon;

    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = FindFirstObjectByType<Camera>();
        _itemIcon.sprite = _itemData.Icon;
    }

    private void LateUpdate()
    {
        if (_mainCamera == null) return;
        _itemIcon.transform.forward = _mainCamera.transform.forward;
    }

    private void RotateIcon()
    {
        
    }
}
