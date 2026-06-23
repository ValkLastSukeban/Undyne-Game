using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackManager : MonoBehaviour
{
    [SerializeField] private List<EnemyAttack> _attackList = new List<EnemyAttack>();
    private int _actualAttackNumber = 0;
    private Vector3 _targetPosition;
    internal List<EnemyAttack> AttackList => _attackList;
    internal int ActualAttackNumber => _actualAttackNumber;

    private void OnValidate()
    {
        if (_attackList.Count == 0)
        {
            Debug.LogWarning("Attach attacks to " + gameObject.name);
        }
    }
    public void Attack()
    {
        _attackList[_actualAttackNumber].Attack(_targetPosition);
    }
    
    internal void PrepareForNextAttack(Vector3 targetPosition)
    {
        _targetPosition = targetPosition;
        _actualAttackNumber++;
        if (_actualAttackNumber >= _attackList.Count)
        {
            _actualAttackNumber = 0;
        }
    }
}
