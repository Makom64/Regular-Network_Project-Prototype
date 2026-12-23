using System.Collections.Generic;
using UnityEngine;

public class ChainController : MonoBehaviour
{
    [Header("사슬 프리팹")] [SerializeField] private GameObject _chainPartPrefab;
    [Header("플레이어 위치")] [SerializeField] private Transform[] _players = new Transform[2];
    [Header("생성할 사슬 수")] [SerializeField] private int _partsCount;

    [Header("자식 사슬 오브젝트들")]
    [SerializeField] private List<ConfigurableJoint> _chainParts;

    private void Awake()
    {
        
    }

    private void ConnetChains(int chainCount)
    {
        
    }

    private void SetPositionInPlayers()
    {
        float targetPos = Vector3.Distance(_players[0].position, _players[1].position);
        Vector3 tempDirection = new Vector3(_players[1].position.x - _players[0].position.x,
            _players[1].position.y - _players[0].position.y,
            _players[1].position.z - _players[0].position.z);
    }

    private void SpawnChainPart()
    {
        Instantiate(
            _chainPartPrefab,
            transform);
    }
    
}
