using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PickUpItem : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private Image _itemIcon;
    [SerializeField] private LayerMask _playerLayer;
    
    private Camera _camera;
    private Vector3 _showDirection;
    private PlayerItemController _playerItemController;

    private void Awake()
    {
        _itemIcon.sprite = _itemData.Icon;
        _camera = Camera.main;
    }

    private void LateUpdate()
    {
        _showDirection = _camera.transform.position - _itemIcon.transform.position;
        _itemIcon.transform.forward = _showDirection;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position, 0.5f);
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.layer == _playerLayer.value)
        {
            _playerItemController.GameObject = col.gameObject;
            _playerItemController._onItemChanged += AddItem;
            _playerItemController._onItemChanged.Invoke(_playerItemController._items);
        }
    }

    private void AddItem(List<ItemData> items)
    {
        _playerItemController._items.Add(_itemData);
        Destroy(gameObject);
    }
}
