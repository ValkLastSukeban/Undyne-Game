using System;
using UnityEngine;

public class PlayerAnimationManager : MonoBehaviour
{
    private Animator animator = null;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    internal void Initialize(float _initialAttackSpeed, float _initialMoveSpeed)
    {
        SetIsAlive(true);
        SetAttackSpeed(_initialAttackSpeed);
        SetMovementSpeed(_initialMoveSpeed);
    }

    internal void SetAttackSpeed(float _amount)
    {
        animator.SetFloat("attackSpeed", _amount);
    }

    internal void SetMovementSpeed(float _amount)
    {
        animator.SetFloat("movementSpeed", _amount);
    }

    internal void StartAttacking(int _attackNumber)
    {
        animator.SetInteger("actualAttackNumber", _attackNumber);
        animator.SetBool("isAttacking", true);
    }

    internal void FinishAttacking()
    {
        animator.SetBool("isAttacking", false);
    }

    internal bool GetIsAttacking() {
        return animator.GetBool("isAttacking");
    }

    internal void SetIsMoving(bool _isMoving)
    {
        animator.SetBool("isMoving", _isMoving);
    }

    internal bool GetIsMoving()
    {
        return animator.GetBool("isMoving");
    }

    internal void IsLimitBreaking()
    {
        animator.SetBool("limitBreak", true);
    }

    internal void SetIsDashing(bool _value)
    {
        animator.SetBool("isDashing", _value);
    }

    internal bool GetIsDashing(){
        return animator.GetBool("isDashing");
    }

    internal void SetIsAlive(bool _value)
    {
        animator.SetBool("isAlive", _value);
    }

    internal bool GetIsAlive()
    {
        return animator.GetBool("isAlive");
    }
}
