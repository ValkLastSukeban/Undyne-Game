using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimationManager : MonoBehaviour
{
    private Animator _animator = null;
    [SerializeField] private string _spawnParamName = "isSpawning";
    [SerializeField] private string _attackParamName = "isAttacking";
    [SerializeField] private string _moveParamName = "isMoving";
    [SerializeField] private string _damagedParamName = "isDamaged";
    [SerializeField] private string _actualAttackNumberParamName = "actualAttackNumber";

    [Space]
    [SerializeField] private string _spawnAnimation = "Spawn";
    [SerializeField] private string _attackAnimation = "Attack";
    [SerializeField] private string _moveAnimation = "Move";
    [SerializeField] private string _damagedAnimation = "Damaged";

    internal void Initialize()
    {
        _animator = GetComponent<Animator>();
    }

    internal bool IsMoving => _animator.GetCurrentAnimatorStateInfo(0).IsName(_moveAnimation);
    internal bool IsAttacking => _animator.GetCurrentAnimatorStateInfo(0).IsName(_attackAnimation);
    internal bool IsSpawning => _animator.GetCurrentAnimatorStateInfo(0).IsName(_spawnAnimation);
    internal bool IsDamaged => _animator.GetCurrentAnimatorStateInfo(0).IsName(_damagedAnimation);

    // public bool GetIsMoving()
    // {
    //     return animator.GetBool("isMoving");
    // }

    public void SetIsMoving(bool _isMoving)
    {
        _animator.SetBool(_moveParamName, _isMoving);
    }
    // public bool GetIsAttacking()
    // {
    //     return animator.GetBool("isAttacking");
    // }

    public void SetIsAttacking(int _actualAttackNumber)
    {
        _animator.SetInteger(_actualAttackNumberParamName, _actualAttackNumber);
        _animator.SetBool(_attackParamName, true);
    }

    public void FinishedAttackAnimation()
    {
        _animator.SetBool(_attackParamName, false);
    }

    public void SetIsDamaged()
    {
        _animator.SetTrigger(_damagedParamName);
    }

    // public bool GetIsSpawning(){
    //     return animator.GetBool("isSpawning");
    // }

    public void SetIsSpawning(bool _value)
    {
        _animator.SetBool(_spawnParamName, _value);
    }

    public void FinishedSpawningAnimation()
    {
        _animator.SetBool(_spawnParamName, false);
    }
}
