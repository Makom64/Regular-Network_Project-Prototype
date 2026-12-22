using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSellect : MonoBehaviour
{
    [SerializeField] private List<GameObject> _characterPrefabs;
    [SerializeField] private List<Button> _slots;
    [SerializeField] private Transform _spawnPoint;

    private int _slotNumber;

    private void OnEnable()
    {
        BindButtonActions();
    }
    
    private void OnDisable()
    {
        UnbindButtonActions();
    }

    private void BindButtonActions()
    {
        for (int a = 0; a < _characterPrefabs.Count; a++)
        {
            _slotNumber = a;
            _slots[a].onClick.AddListener(SpawnCharacter);
        }
    }

    private void UnbindButtonActions()
    {
        for (int a = 0; a < _characterPrefabs.Count; a++)
        {
            _slotNumber = a;
            _slots[a].onClick.RemoveAllListeners();
        }
    }

    private void SpawnCharacter()
    {
        Instantiate(_characterPrefabs[_slotNumber], _spawnPoint.position, Quaternion.identity);
        HideCanvas();
    }

    private void HideCanvas()
    {
        gameObject.SetActive(false);
    }
}
