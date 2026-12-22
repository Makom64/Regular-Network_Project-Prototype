using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "ScriptableObjects/ItemData")]
public class ItemData : ScriptableObject
{
    [Header("이름")] public string Name; 
    [Header("설명")] public string Description;
    [Header("아이템 아이콘")] public Sprite Icon;
}
