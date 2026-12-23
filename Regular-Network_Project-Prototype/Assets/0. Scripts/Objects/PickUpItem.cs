using System;
using UnityEngine;
using UnityEngine.UI;

public class PickUpItem : MonoBehaviour
{
    [SerializeField] private ItemData _itemData;
    [SerializeField] private Image _itemIcon;
    [SerializeField] private LayerMask _playerLayer;
    
    private Camera _camera;
    private Vector3 _showDirection;
    private PlayerItemController _playerItem;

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
        Debug.Log($"{_itemData.Name} : 충돌체 감지");
        if (col.gameObject.TryGetComponent(out _playerItem))
        {
            Debug.Log($"{_itemData.Name} : 플레이어 인식함");
            col.GetComponent<PlayerItemController>().AddItem(_itemData);
            Destroy(gameObject);
        }
    }
}
